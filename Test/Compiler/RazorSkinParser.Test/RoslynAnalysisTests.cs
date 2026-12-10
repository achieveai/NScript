using Microsoft.VisualStudio.TestTools.UnitTesting;
using FluentAssertions;
using NScript.RazorSkin;
using NScript.RazorSkin.TemplateIR;
using System.Linq;

namespace RazorSkinParser.Test
{
    [TestClass]
    public class RoslynAnalysisTests
    {
        private const string FrameworkStubs = @"
namespace Sunlight.Framework.Observables
{
    public interface INotifyPropertyChanged { }
    public class ObservableObject : INotifyPropertyChanged
    {
        protected void FirePropertyChanged(string name) { }
    }
    public interface IObservableCollection { }
    public class ObservableCollection<T> : ObservableObject, IObservableCollection { }
}";

        [TestMethod]
        public void ClassifiesObservablePropertyAsOneWay()
        {
            var vmSource = @"
using Sunlight.Framework.Observables;
public class TestVM : ObservableObject
{
    public string Name { get; set; }
}";
            var template = "@model TestVM\n\n<div>@Model.Name</div>";
            var ir = BuildAndAnalyze(template, vmSource);

            var binding = ir.Children.OfType<ExpressionBindingNode>().First();
            binding.Classification.Mode.Should().Be(BindingMode.OneWay);
        }

        [TestMethod]
        public void ClassifiesNonObservablePropertyAsOneTime()
        {
            var vmSource = @"
public class TestVM
{
    public string AppVersion { get; set; }
}";
            var template = "@model TestVM\n\n<div>@Model.AppVersion</div>";
            var ir = BuildAndAnalyze(template, vmSource);

            var binding = ir.Children.OfType<ExpressionBindingNode>().First();
            binding.Classification.Mode.Should().Be(BindingMode.OneTime);
        }

        [TestMethod]
        public void DetectsObservableCollectionInForeach()
        {
            var vmSource = @"
using Sunlight.Framework.Observables;
public class TestVM : ObservableObject
{
    public ObservableCollection<string> Items { get; set; }
}";
            var template = "@model TestVM\n\n@foreach (var item in Model.Items)\n{\n    <li>@item</li>\n}";
            var ir = BuildAndAnalyze(template, vmSource);

            var loop = ir.Children.OfType<LoopNode>().First();
            loop.IsObservableCollection.Should().BeTrue();
        }

        private SkinTemplateNode BuildAndAnalyze(string template, string vmSource)
        {
            var preprocessed = RazorSkinPreprocessor.Process(template);
            var parsed = RazorParserPhase.Parse("TestSkin", preprocessed.CleanedTemplate);
            var ir = TemplateIRBuilder.Build("TestSkin", preprocessed, parsed);

            RoslynAnalysisPhase.RefineClassifications(
                ir,
                parsed.GeneratedCSharp,
                new[] { FrameworkStubs, vmSource });

            return ir;
        }

        private static System.Collections.Generic.IEnumerable<T> FindNodes<T>(IRNode root) where T : IRNode
        {
            if (root is T match) yield return match;
            foreach (var child in root.Children)
                foreach (var found in FindNodes<T>(child))
                    yield return found;
            if (root is ConditionalNode cond)
            {
                foreach (var child in cond.TrueBranch)
                    foreach (var found in FindNodes<T>(child))
                        yield return found;
                foreach (var child in cond.FalseBranch)
                    foreach (var found in FindNodes<T>(child))
                        yield return found;
            }
            else if (root is LoopNode loop)
            {
                foreach (var child in loop.ItemTemplate)
                    foreach (var found in FindNodes<T>(child))
                        yield return found;
            }
        }

        // --- LIMIT-006: Sub-control property binding analysis ---

        [TestMethod]
        public void SubControlBinding_PromotedToOneWay_WhenSourceIsObservable()
        {
            var vmSource = @"
using Sunlight.Framework.Observables;
public class TestVM : ObservableObject
{
    public string SearchQuery { get; set; }
}";
            var template = @"
@model TestVM
<div><SearchBox Query=""Model.SearchQuery"" /></div>";

            var ir = BuildAndAnalyze(template, vmSource);

            // Recursively find SubControlNode in the tree
            var subControl = FindNodes<SubControlNode>(ir).FirstOrDefault();

            subControl.Should().NotBeNull("template should contain a SubControlNode");
            subControl.PropertyBindings.Should().HaveCount(1);
            subControl.PropertyBindings[0].Classification.Mode.Should().Be(BindingMode.OneWay,
                "observable property binding should be promoted to OneWay");
            subControl.PropertyBindings[0].Classification.Dependencies.Should().HaveCount(1);
            subControl.PropertyBindings[0].Classification.Dependencies[0].PropertyName.Should().Be("SearchQuery");
        }

        [TestMethod]
        public void SubControlBinding_KeepsTheFullChainOfAMultiHopPath()
        {
            // Issue #184: DataContext="@Model.A.B" kept only the root ("A"), so the topology
            // bound the kid to Model.A instead of Model.A.B.
            var vmSource = @"
using Sunlight.Framework.Observables;
public class Probe : ObservableObject { public string Text { get; set; } }
public class Middle : ObservableObject { public Probe B { get; set; } }
public class TestVM : ObservableObject
{
    public Middle A { get; set; }
}";
            var template = @"
@model TestVM
<div><Kid DataContext=""@Model.A.B"" /></div>";

            var ir = BuildAndAnalyze(template, vmSource);

            var dependency = FindNodes<SubControlNode>(ir).Single().PropertyBindings.Single()
                .Classification.Dependencies.Should().ContainSingle().Subject;
            dependency.PropertyName.Should().Be("A");
            dependency.PropertyChain.Should().Be("A.B");
        }

        [TestMethod]
        public void SubControlBinding_KeepsTheFullChainOfAMultiHopControlPath()
        {
            // Issue #184, Control.* side: @Control.A.B must keep "A.B" as well.
            var vmSource = @"
using Sunlight.Framework.Observables;
public class Probe : ObservableObject { public string Text { get; set; } }
public class Middle : ObservableObject { public Probe B { get; set; } }
public class TestVM : ObservableObject { public string Name { get; set; } }
public class HostControl : ObservableObject
{
    public Middle A { get; set; }
}";
            var template = @"
@model TestVM
@control HostControl
<div><Kid DataContext=""@Control.A.B"" /></div>";

            var ir = BuildAndAnalyze(template, vmSource);

            var dependency = FindNodes<SubControlNode>(ir).Single().PropertyBindings.Single()
                .Classification.Dependencies.Should().ContainSingle().Subject;
            dependency.SourceKind.Should().Be(BindingSourceKind.TemplateParent);
            dependency.PropertyName.Should().Be("A");
            dependency.PropertyChain.Should().Be("A.B");
        }

        [TestMethod]
        public void SubControlBinding_StaysOneTime_WhenSourceIsNotObservable()
        {
            var vmSource = @"
public class PlainVM
{
    public string SearchQuery { get; set; }
}";
            var template = @"
@model PlainVM
<div><SearchBox Query=""Model.SearchQuery"" /></div>";

            var ir = BuildAndAnalyze(template, vmSource);

            var subControl = FindNodes<SubControlNode>(ir).FirstOrDefault();

            subControl.Should().NotBeNull();
            subControl.PropertyBindings.Should().HaveCount(1);
            subControl.PropertyBindings[0].Classification.Mode.Should().Be(BindingMode.OneTime,
                "non-observable property binding should stay OneTime");
        }

        [TestMethod]
        public void ForeachSubControlRecognizesParentAndItemObservableSources()
        {
            var vmSource = @"
using Sunlight.Framework.Observables;
public class TestVM : ObservableObject
{
    public string Name { get; set; }
    public ObservableCollection<ItemVM> Items { get; set; }
}
public class ItemVM : ObservableObject
{
    public string Name { get; set; }
}";
            var template = @"
@model TestVM
@foreach (var item in Model.Items)
{
    <SearchBox ParentName=""@Model.Name"" ItemName=""@item.Name"" />
}";

            var ir = BuildAndAnalyze(template, vmSource);
            var bindings = FindNodes<SubControlNode>(ir).Single().PropertyBindings;

            bindings.Should().HaveCount(2);
            bindings.Should().OnlyContain(binding =>
                binding.Classification.Mode == BindingMode.OneWay
                && binding.Classification.Dependencies.Single().PropertyName == "Name");
            var topology = NScript.RazorSkin.CodeGen.GraphTopologyBuilder.Build(ir)
                .Collections.Single().ItemTopology;
            topology.Subscriptions.Should().Contain(entry =>
                entry.PropertyName == "Name" && entry.SourceSlot == 0);
            topology.Subscriptions.Should().Contain(entry =>
                entry.PropertyName == "Name" && entry.SourceSlot == 2);
        }

        [TestMethod]
        public void ForeachSubControlMixedExpressionRetainsBothSourceIdentities()
        {
            var vmSource = @"
using Sunlight.Framework.Observables;
public class TestVM : ObservableObject
{
    public string Name { get; set; }
    public ObservableCollection<ItemVM> Items { get; set; }
}
public class ItemVM : ObservableObject
{
    public string Name { get; set; }
}";
            var template = @"
@model TestVM
@foreach (var item in Model.Items)
{
    <SearchBox Text=""@(Model.Name + item.Name)"" />
}";

            var ir = BuildAndAnalyze(template, vmSource);
            var binding = FindNodes<SubControlNode>(ir).Single().PropertyBindings.Single();
            binding.Classification.Dependencies.Should().HaveCount(2);
            var topology = NScript.RazorSkin.CodeGen.GraphTopologyBuilder.Build(ir)
                .Collections.Single().ItemTopology;
            topology.Subscriptions.Should().Contain(entry =>
                entry.PropertyName == "Name" && entry.SourceSlot == 0);
            topology.Subscriptions.Should().Contain(entry =>
                entry.PropertyName == "Name" && entry.SourceSlot == 2);
            topology.GetterExpressions.Should().Contain("Model.Name").And.Contain("item.Name");
        }

        [TestMethod]
        public void ForeachVariableEndingInModel_IsNotReadAsTheTemplateModel()
        {
            // "viewModel.Name" contains "Model.Name"; only the loop item is a source.
            var vmSource = @"
using Sunlight.Framework.Observables;
public class TestVM : ObservableObject
{
    public string Name { get; set; }
    public ObservableCollection<ItemVM> Items { get; set; }
}
public class ItemVM : ObservableObject
{
    public string Name { get; set; }
}";
            var template = @"
@model TestVM
@foreach (var viewModel in Model.Items)
{
    <span title=""@viewModel.Name"">@viewModel.Name</span>
    <SearchBox Text=""@viewModel.Name"" />
}";

            var ir = BuildAndAnalyze(template, vmSource);

            var classifications = FindNodes<ExpressionBindingNode>(ir).Select(binding => binding.Classification)
                .Concat(FindNodes<SubControlNode>(ir).SelectMany(sub => sub.PropertyBindings)
                    .Select(binding => binding.Classification))
                .ToList();
            classifications.Should().HaveCount(3);
            classifications.Should().OnlyContain(classification =>
                classification.Dependencies.Count == 1
                && classification.Dependencies[0].SourceExpressionPrefix != "Model.");

            var itemTopology = NScript.RazorSkin.CodeGen.GraphTopologyBuilder.Build(ir)
                .Collections.Single().ItemTopology;
            itemTopology.GetterExpressions.Should().NotContain("Model.Name", "every read is the loop item's Name");
            itemTopology.Subscriptions.Should().OnlyContain(entry => entry.SourceSlot == 2);
        }

        [DataTestMethod]
        [DataRow("@if (i.Flag) { <span>@i.Name</span> }<SearchBox Value=\"@i.Name\" />", DisplayName = "control after the @if")]
        [DataRow("<SearchBox Value=\"@i.Name\" />@if (i.Flag) { <span>@i.Name</span> }", DisplayName = "control before the @if")]
        public void ForeachSubControlOutsideIf_SharingAnObservableRowValue_KeepsItUngated(string row)
        {
            // After analysis both reads are one-dependency bindings keyed "i.Name", so they share a
            // Property node; the control reads it directly and sits outside the gate.
            var vmSource = @"
using Sunlight.Framework.Observables;
public class TestVM : ObservableObject
{
    public ObservableCollection<ItemVM> Items { get; set; }
}
public class ItemVM : ObservableObject
{
    public bool Flag { get; set; }
    public string Name { get; set; }
}";
            var template = "@model TestVM\n@foreach (var i in Model.Items)\n{\n    <div>" + row + "</div>\n}";

            var ir = BuildAndAnalyze(template, vmSource);
            FindNodes<SubControlNode>(ir).Single().PropertyBindings.Single()
                .Classification.Dependencies.Should().ContainSingle();
            var itemTopology = NScript.RazorSkin.CodeGen.GraphTopologyBuilder.Build(ir)
                .Collections.Single().ItemTopology;

            int controlRead = itemTopology.SubControls.Single().PropertyBindings.Single().NodeIdx;
            int textRead = itemTopology.ParentIndices[itemTopology.DomTargets.Single().NodeIdx].Single();
            textRead.Should().Be(controlRead, "both read one i.Name Property node");
            itemTopology.GateIndices[controlRead].Should().Be(-1, "the control outside the @if needs i.Name while it is closed");
        }

        // --- Chained and computed loop sources (1.1.12) ---

        [TestMethod]
        public void ForeachOverChainedPath_TypesLoopVariableAndDetectsObservableCollection()
        {
            // @foreach (var w in Model.Child.Items) used to fail with ERR0123 because the loop
            // item type was resolved from a single hop only, leaving @w.Name unresolvable.
            var vmSource = @"
using Sunlight.Framework.Observables;
public class TestVM : ObservableObject
{
    public ChildVM Child { get; set; }
}
public class ChildVM : ObservableObject
{
    public ObservableCollection<ItemVM> Items { get; set; }
}
public class ItemVM : ObservableObject
{
    public string Name { get; set; }
}";
            var template = @"
@model TestVM
@foreach (var w in Model.Child.Items)
{
    <span>@w.Name</span>
}";

            var ir = BuildAndAnalyze(template, vmSource);
            var loop = ir.Children.OfType<LoopNode>().Single();
            loop.IsObservableCollection.Should().BeTrue("the final hop is an ObservableCollection");

            var binding = FindNodes<ExpressionBindingNode>(loop).Single();
            binding.Classification.Mode.Should().Be(BindingMode.OneWay,
                "the loop variable is typed as ItemVM, whose Name is observable");
            binding.Classification.Dependencies.Single().PropertyName.Should().Be("Name");

            var topology = NScript.RazorSkin.CodeGen.GraphTopologyBuilder.Build(ir);
            var collIdx = topology.Collections.Single().NodeIdx;
            topology.Subscriptions.Single(s => s.NodeIdx == collIdx).PathSegments.Should().Equal("Child", "Items");
        }

        [TestMethod]
        public void NestedForeachOverLoopVariableGetter_TypesInnerLoopVariable()
        {
            // The inner loop's source is a computed getter of the OUTER loop variable (c.TagsView),
            // so the inner item type must be resolved against the outer item type, not the model.
            var vmSource = @"
using Sunlight.Framework.Observables;
public class TestVM : ObservableObject
{
    public ObservableCollection<ChildVM> Children { get; set; }
}
public class ChildVM : ObservableObject
{
    public ObservableCollection<TagVM> Tags { get; set; }
    public ObservableCollection<TagVM> TagsView { get { return this.Tags; } }
}
public class TagVM : ObservableObject
{
    public string Label { get; set; }
}";
            var template = @"
@model TestVM
@foreach (var c in Model.Children)
{
    <div>
    @foreach (var t in c.TagsView)
    {
        <span>@t.Label</span>
    }
    </div>
}";

            var ir = BuildAndAnalyze(template, vmSource);
            var outer = ir.Children.OfType<LoopNode>().Single();
            var inner = FindNodes<LoopNode>(outer).Single(l => l != outer);
            inner.IsObservableCollection.Should().BeTrue();

            var binding = FindNodes<ExpressionBindingNode>(inner).Single();
            binding.Classification.Mode.Should().Be(BindingMode.OneWay,
                "t is typed as TagVM, whose Label is observable");
            binding.Classification.Dependencies.Single().PropertyName.Should().Be("Label");
        }

        // --- LIMIT-001: Getter-only observable property classification ---

        [TestMethod]
        public void GetterOnlyObservableProperty_PromotedToOneWay()
        {
            var vmSource = @"
using Sunlight.Framework.Observables;
public class TestVM : ObservableObject
{
    public string Name { get; set; }
    public bool HasName => !string.IsNullOrEmpty(Name);
}";
            var template = @"
@model TestVM
<span>@Model.HasName</span>";

            var ir = BuildAndAnalyze(template, vmSource);

            var binding = ir.Children.OfType<ExpressionBindingNode>()
                .Concat(ir.Children.SelectMany(n => n.Children.OfType<ExpressionBindingNode>()))
                .FirstOrDefault(b => b.Classification.CSharpExpression.Contains("HasName"));

            binding.Should().NotBeNull("template should contain a HasName binding");
            binding.Classification.Mode.Should().Be(BindingMode.OneWay,
                "getter-only property on observable type should be promoted to OneWay (LIMIT-001)");
        }
    }
}
