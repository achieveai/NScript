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
    /// An offset is a DOM boundary point. In a character-data node (Text, Comment or
    /// ProcessingInstruction) it counts UTF-16 code units; in any other node it is the number
    /// of children before the point.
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

        /// <summary>
        /// The boundary offset in <see cref="StartContainer"/>: UTF-16 code units in a Text,
        /// Comment or ProcessingInstruction node, else the number of children before the point.
        /// </summary>
        public extern int StartOffset
        { get; }

        public extern Node EndContainer
        { get; }

        /// <summary>
        /// The boundary offset in <see cref="EndContainer"/>: UTF-16 code units in a Text,
        /// Comment or ProcessingInstruction node, else the number of children before the point.
        /// </summary>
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
        /// Sets the start. The offset counts UTF-16 code units in a Text, Comment or
        /// ProcessingInstruction node, else children before the point. When the start moves past the end, the end moves to it.
        /// </summary>
        public extern void SetStart(Node node, int offset);

        /// <summary>
        /// Sets the end. The offset counts UTF-16 code units in a Text, Comment or
        /// ProcessingInstruction node, else children before the point. When the end moves before the start, the start moves to it.
        /// </summary>
        public extern void SetEnd(Node node, int offset);

        /// <summary>
        /// Moves the end to the start (true) or the start to the end (false).
        /// </summary>
        public extern void Collapse(bool toStart);

        /// <summary>
        /// Spans the node itself: both points are in its parent, before and after it.
        /// </summary>
        public extern void SelectNode(Node node);

        /// <summary>
        /// Spans the node's contents: both points are in the node, from 0 to its length.
        /// </summary>
        public extern void SelectNodeContents(Node node);

        /// <summary>
        /// Copies the range; changing the copy leaves this one as it was.
        /// </summary>
        public extern DomRange CloneRange();
    }
}
