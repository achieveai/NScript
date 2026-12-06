namespace NScript.JSParser.Test
{
    using MoreLinq;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using NScript.JST.Visitors;
    using System.Linq;
    using NScript.JST;

    [TestClass]
    public class JstOptimizerTests
    {
        const string InlineResourceNS = "NScript.JSParser.Test.InlineOptimizers.";

        [TestMethod]
        public void JstInlinableVisitorTest()
        {
            var scopeBlock = JSParserAndGeneratorHelper.ReadJstFromResourceScript(
                InlineResourceNS + "SimpleInlinableMethods.js");

            var inlinableVisitor = new InlineableVisitor();
            var jsVisitor = inlinableVisitor as IJstVisitor;
            jsVisitor.DispatchStatement(scopeBlock);

            var dict = inlinableVisitor.Functions
                .Select(kv => (kv.Key.SuggestedName, kv.Value))
                .ToDictionary(kv => kv.SuggestedName, kv => kv.Value);

            Assert.IsTrue(dict["add"].SimpleInlinableMethod);
            Assert.IsTrue(dict["isMatch"].SimpleInlinableMethod);
            Assert.IsTrue(dict["add2"].SimpleMethodProxy);
            Assert.IsTrue(dict["add2"].SimpleInlinableMethod);
            Assert.IsTrue(dict["add3"].SimpleInlinableMethod);
            Assert.IsFalse(dict["add"].SimpleMethodProxy);
            Assert.IsFalse(dict["isMatch"].SimpleMethodProxy);
            Assert.IsFalse(dict["add3"].SimpleMethodProxy);
        }

        [TestMethod]
        public void JstIdentifierCounterVisitorTest()
        {
            var matchers = ScopeIdentifierUsageMatcher.ListReadYamlFromResource(
                InlineResourceNS + "SimpleInlinableUsageCountTest.yaml");
            var scopeBlock = JSParserAndGeneratorHelper.ReadJstFromResourceScript(
                InlineResourceNS + "SimpleInlinableMethods.js");

            matchers[0].AssertUsage(scopeBlock.Scope);

            scopeBlock.Scope.ResetUsageCounter();
            matchers[1].AssertUsage(scopeBlock.Scope);

            var identCounter = new IdentifierCounterVisitor();
            ((IJstVisitor)identCounter).DispatchStatement(scopeBlock);

            matchers[2].AssertUsage(scopeBlock.Scope);
        }

        // A null label is `default:`.
        [TestMethod]
        public void TransformKeepsDefaultGroupedWithOtherLabels()
        {
            var scope = new IdentifierScope(true);
            Expression Number(int value) => new NumberLiteralExpression(scope, value);
            var statement = new SwitchBlockStatement(
                null,
                scope,
                Number(0),
                new()
                {
                    (new() { Number(1), null }, new BreakStatement(null, scope)),
                    (new() { null, Number(2) }, new BreakStatement(null, scope)),
                });

            var result = (SwitchBlockStatement)new MethodNameRemover().DispatchStatementExt(statement);

            CollectionAssert.AreEqual(
                new[] { "1 default", "default 2" },
                result.CaseBlocks
                    .Select(caseBlock => string.Join(" ", caseBlock.cases.Select(label => label == null ? "default" : ((NumberLiteralExpression)label).Number.ToString())))
                    .ToArray());
        }

        [DataTestMethod]
        // [DataRow("SimpleInlinableMethods.js", "SimpleProxyFixerUsageCount.yaml")]
        // [DataRow("ProxyMethodRegressions.js", "ProxyMethodRegressions.yaml", "ProxyMethodRegressions_Post.js")]
        [DataRow("MethodDisappearingRegression1.js", null, "MethodDisappearingRegression1_Post.js")]
        public void JstProxyFixerVisitorTest(
            string jsFileName,
            string verifyFileName,
            string postJsFileName = null)
        {
            var identCounter = new IdentifierCounterVisitor();
            var unusedMethodRemover = new UnusedMethodRemover();
            var inlinableVisitor = new InlineableVisitor();
            var methodNameRemover = new MethodNameRemover();

            var scopeBlock = JSParserAndGeneratorHelper.ReadJstFromResourceScript(
                InlineResourceNS + jsFileName);
            ((IJstVisitor)inlinableVisitor).DispatchStatement(scopeBlock);

            var proxyFixer = new ProxyFixer(inlinableVisitor.Functions);
            var block = proxyFixer.DispatchStatementExt(scopeBlock);

            block.Scope.ResetUsageCounter();

            ((IJstVisitor)identCounter).DispatchStatement(block);

            var matcher = verifyFileName != null
                ? ScopeIdentifierUsageMatcher.ListReadYamlFromResource(InlineResourceNS + verifyFileName)
                : null;

            matcher?[0].AssertUsage(block.Scope);
            block = methodNameRemover.DispatchStatementExt(
                unusedMethodRemover.DispatchStatementExt(block));
            block.Scope.ResetUsageCounter();
            ((IJstVisitor)identCounter).DispatchStatement(block);
            matcher?[1].AssertUsage(block.Scope);

            if (postJsFileName != null)
            {
                JSParserAndGeneratorHelper.CompareJstTokens(
                    block as ScopeBlock,
                    InlineResourceNS + postJsFileName);
            }
        }
    }
}
