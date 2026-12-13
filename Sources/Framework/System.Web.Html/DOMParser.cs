//-----------------------------------------------------------------------
// <copyright file="DOMParser.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace System.Web.Html
{
    using System.Runtime.CompilerServices;

    /// <summary>
    /// The browser's DOMParser: parses markup into a new, detached <see cref="Document"/>.
    /// Scripts in the parsed markup do not run.
    /// </summary>
    [IgnoreNamespace]
    public sealed class DOMParser
    {
        /// <summary>
        /// Creates a parser.
        /// </summary>
        public extern DOMParser();

        /// <summary>
        /// Parses <paramref name="markup"/> into a new document.
        /// </summary>
        /// <param name="markup"> The markup. </param>
        /// <param name="mimeType"> One of the <see cref="DOMParserMimeType"/> values. </param>
        /// <returns> The parsed document. </returns>
        public extern Document ParseFromString(string markup, string mimeType);
    }

    /// <summary>
    /// Values for the mimeType of <see cref="DOMParser.ParseFromString(string, string)"/>.
    /// </summary>
    public static class DOMParserMimeType
    {
        public const string TextHtml = "text/html";
        public const string TextXml = "text/xml";
        public const string ApplicationXml = "application/xml";
        public const string ApplicationXhtmlXml = "application/xhtml+xml";
        public const string ImageSvgXml = "image/svg+xml";
    }
}
