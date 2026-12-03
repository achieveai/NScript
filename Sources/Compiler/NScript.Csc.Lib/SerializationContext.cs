
namespace NScript.Csc.Lib
{
    using Microsoft.CodeAnalysis;
    using Microsoft.CodeAnalysis.CSharp;

    internal class SerializationContext
    {
        public SerializationContext(SymbolSerializer symbolSerializer, CSharpCompilation compilation)
        {
            SymbolSerializer = symbolSerializer;
            Compilation = compilation;
        }

        public SymbolSerializer SymbolSerializer
        { get; }

        public CSharpCompilation Compilation
        { get; }

        public int Depth
        { get; set; }
    }
}