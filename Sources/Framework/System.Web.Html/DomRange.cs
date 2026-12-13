//-----------------------------------------------------------------------
// <copyright file="DomRange.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace System.Web.Html
{
    using System.Runtime.CompilerServices;

    /// <summary>
    /// The browser's <c>Range</c>: a span of the document between two points. Named DomRange
    /// so it does not clash with <see cref="System.Range"/> in files that use <c>System</c>.
    /// Its layout reads (getBoundingClientRect, getClientRects) are left out on purpose; see ADR 0015.
    /// </summary>
    [IgnoreNamespace, ScriptName("Range")]
    public sealed class DomRange
    {
        /// <summary>
        /// Makes a collapsed range at the start of the document.
        /// </summary>
        public extern DomRange();

        public extern Node StartContainer
        { get; }

        public extern int StartOffset
        { get; }

        public extern Node EndContainer
        { get; }

        public extern int EndOffset
        { get; }

        /// <summary>
        /// True when the start and end are the same point.
        /// </summary>
        public extern bool Collapsed
        { get; }

        public extern Node CommonAncestorContainer
        { get; }

        /// <summary>
        /// Sets the start: a character offset in a text node, else a child index.
        /// </summary>
        public extern void SetStart(Node node, int offset);

        /// <summary>
        /// Sets the end: a character offset in a text node, else a child index.
        /// </summary>
        public extern void SetEnd(Node node, int offset);

        /// <summary>
        /// Moves the end to the start (true) or the start to the end (false).
        /// </summary>
        public extern void Collapse(bool toStart);

        public extern void SelectNode(Node node);

        public extern void SelectNodeContents(Node node);

        public extern DomRange CloneRange();
    }
}
