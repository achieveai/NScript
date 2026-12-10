using Mono.Cecil;
using NScript.Utils;

namespace NScript.CLR.AST
{
    /// <summary>
    /// The value a <see cref="RecursivePattern"/> tests, read by each of its accesses. Stage 2
    /// replaces it with the JS value under test; it is compared by reference.
    /// </summary>
    public sealed class PatternInputExpression : Expression
    {
        private readonly TypeReference type;

        public PatternInputExpression(ClrContext context, Location location, TypeReference type)
            : base(context, location)
            => this.type = type;

        public override TypeReference ResultType => type;
    }
}
