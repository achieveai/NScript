//-----------------------------------------------------------------------
// <copyright file="Selection.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace System.Web.Html
{
    using System;
    using System.Runtime.CompilerServices;

    /// <summary>
    /// The document's text selection, from <see cref="Document.GetSelection"/>. The anchor is
    /// where the selection starts and the focus where it ends; the focus may come first.
    /// </summary>
    [IgnoreNamespace]
    public class Selection
    {
        private extern Selection();

        /// <summary>
        /// The node the selection starts in; null when nothing is selected.
        /// </summary>
        public extern Node AnchorNode
        { get; }

        /// <summary>
        /// The offset in <see cref="AnchorNode"/>: a character for a text node, else a child index.
        /// </summary>
        public extern int AnchorOffset
        { get; }

        /// <summary>
        /// The node the selection ends in; null when nothing is selected.
        /// </summary>
        public extern Node FocusNode
        { get; }

        /// <summary>
        /// The offset in <see cref="FocusNode"/>: a character for a text node, else a child index.
        /// </summary>
        public extern int FocusOffset
        { get; }

        /// <summary>
        /// True when the selection is a caret: start and end are the same point.
        /// </summary>
        public extern bool IsCollapsed
        { get; }

        /// <summary>
        /// The number of ranges: 0 or 1 in every current browser.
        /// </summary>
        public extern int RangeCount
        { get; }

        /// <summary>
        /// Gets a range of the selection. Throws when <paramref name="index"/> is out of range.
        /// </summary>
        public extern DomRange GetRangeAt(int index);

        /// <summary>
        /// Adds a range. Browsers keep one range, so call <see cref="RemoveAllRanges"/> first.
        /// </summary>
        public extern void AddRange(DomRange range);

        /// <summary>
        /// Clears the selection.
        /// </summary>
        public extern void RemoveAllRanges();

        /// <summary>
        /// Selects from the anchor point to the focus point, in either direction.
        /// </summary>
        public extern void SetBaseAndExtent(Node anchorNode, int anchorOffset, Node focusNode, int focusOffset);

        /// <summary>
        /// Puts a caret at the given point.
        /// </summary>
        public extern void Collapse(Node node, int offset);
    }
}
