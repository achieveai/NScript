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
    /// An offset is a DOM boundary point. In a character-data node (Text, Comment or
    /// ProcessingInstruction) it counts UTF-16 code units; in any other node it is the number
    /// of children before the point.
    /// </summary>
    [IgnoreNamespace]
    public class Selection
    {
        private extern Selection();

        /// <summary>
        /// The node the selection starts in; null when the selection is empty.
        /// </summary>
        public extern Node AnchorNode
        { get; }

        /// <summary>
        /// The boundary offset in <see cref="AnchorNode"/>: UTF-16 code units in a Text, Comment
        /// or ProcessingInstruction node, else the number of children before the point. 0 when the selection is empty.
        /// </summary>
        public extern int AnchorOffset
        { get; }

        /// <summary>
        /// The node the selection ends in; null when the selection is empty.
        /// </summary>
        public extern Node FocusNode
        { get; }

        /// <summary>
        /// The boundary offset in <see cref="FocusNode"/>: UTF-16 code units in a Text, Comment
        /// or ProcessingInstruction node, else the number of children before the point. 0 when the selection is empty.
        /// </summary>
        public extern int FocusOffset
        { get; }

        /// <summary>
        /// True for a caret (start and end are the same point) and also for an empty
        /// selection. Check <see cref="RangeCount"/> to tell them apart before calling
        /// <see cref="GetRangeAt"/>.
        /// </summary>
        public extern bool IsCollapsed
        { get; }

        /// <summary>
        /// The number of ranges. 0 when the selection is empty. Chrome and Safari hold at most
        /// one; Firefox can hold several disjoint ranges (for example, table cells).
        /// </summary>
        public extern int RangeCount
        { get; }

        /// <summary>
        /// Gets a range of the selection. Throws an IndexSizeError when
        /// <paramref name="index"/> is negative or not below <see cref="RangeCount"/>,
        /// which includes index 0 of an empty selection.
        /// </summary>
        public extern DomRange GetRangeAt(int index);

        /// <summary>
        /// Adds a range. Chrome and Safari ignore it while the selection already holds one;
        /// Firefox adds it as another range. To replace the selection, call
        /// <see cref="RemoveAllRanges"/> first.
        /// </summary>
        public extern void AddRange(DomRange range);

        /// <summary>
        /// Empties the selection: <see cref="RangeCount"/> becomes 0.
        /// </summary>
        public extern void RemoveAllRanges();

        /// <summary>
        /// Replaces the selection with one range from the anchor point to the focus point, in
        /// either direction. Offsets are DOM boundary offsets, as for <see cref="AnchorOffset"/>.
        /// </summary>
        public extern void SetBaseAndExtent(Node anchorNode, int anchorOffset, Node focusNode, int focusOffset);

        /// <summary>
        /// Replaces the selection with a caret at the given point. A null
        /// <paramref name="node"/> empties the selection instead, as
        /// <see cref="RemoveAllRanges"/> does, so <see cref="GetRangeAt"/> then throws.
        /// </summary>
        public extern void Collapse(Node node, int offset);
    }
}
