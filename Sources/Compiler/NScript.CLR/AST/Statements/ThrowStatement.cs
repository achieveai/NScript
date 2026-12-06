namespace NScript.CLR.AST
{
    using NScript.Utils;

    public class ThrowStatement : Statement
    {
        public ThrowStatement(
            ClrContext context,
            Location location,
            Expression expressionOpt) : base(context, location)
        {
            Expression = expressionOpt;
        }

        /// <summary>
        /// The value thrown, or null for `throw;`, which throws again what the nearest catch caught.
        /// </summary>
        public Expression Expression { get; }
    }
}
