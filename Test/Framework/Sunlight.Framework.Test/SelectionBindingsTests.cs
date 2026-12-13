//-----------------------------------------------------------------------
// <copyright file="SelectionBindingsTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Sunlight.Framework.Test
{
    using System;
    using System.Runtime.CompilerServices;
    using System.Web;
    using System.Web.Html;
    using Sunlight.Framework;
    using SunlightUnit;

    /// <summary>
    /// #239: Selection, Range and focus options, driven against the real document.
    /// Each test selects inside a host with two distinct text nodes, so a binding that
    /// mixes up endpoint nodes fails.
    /// </summary>
    [TestFixture]
    public class SelectionBindingsTests
    {
        [Test]
        public static void AddRangeSelectsAcrossDistinctNodes(Assert assert)
        {
            var doc = Window.Instance.Document;
            var host = SelectionBindingsTests.AttachTwoTexts();
            try
            {
                var first = host.FirstChild.FirstChild;
                var second = host.LastChild.FirstChild;
                var selection = doc.GetSelection();
                try
                {
                    var range = doc.CreateRange();
                    range.SetStart(first, 1);
                    range.SetEnd(second, 3);
                    selection.RemoveAllRanges();
                    selection.AddRange(range);

                    assert.StrictEqual(selection.RangeCount, 1, "RangeCount");
                    assert.StrictEqual(selection.AnchorNode, first, "AnchorNode is the start node");
                    assert.StrictEqual(selection.AnchorOffset, 1, "AnchorOffset");
                    assert.StrictEqual(selection.FocusNode, second, "FocusNode is the end node");
                    assert.StrictEqual(selection.FocusOffset, 3, "FocusOffset");
                    assert.StrictEqual(selection.IsCollapsed, false, "IsCollapsed");

                    var read = selection.GetRangeAt(0);
                    assert.StrictEqual(read.StartContainer, first, "GetRangeAt start node");
                    assert.StrictEqual(read.StartOffset, 1, "GetRangeAt start offset");
                    assert.StrictEqual(read.EndContainer, second, "GetRangeAt end node");
                    assert.StrictEqual(read.EndOffset, 3, "GetRangeAt end offset");
                    assert.Throws(() => selection.GetRangeAt(1), e => SelectionBindingsTests.IsIndexSizeError(e), "GetRangeAt past RangeCount throws IndexSizeError");
                }
                finally
                {
                    selection.RemoveAllRanges();
                }
            }
            finally
            {
                host.Remove();
            }
        }

        [Test]
        public static void EmptySelectionAndCaretAreBothCollapsed(Assert assert)
        {
            var host = SelectionBindingsTests.AttachTwoTexts();
            try
            {
                var first = host.FirstChild.FirstChild;
                var second = host.LastChild.FirstChild;
                var selection = Window.Instance.Document.GetSelection();
                try
                {
                    selection.SetBaseAndExtent(first, 0, second, 2);
                    selection.RemoveAllRanges();
                    assert.StrictEqual(selection.RangeCount, 0, "empty: RangeCount is 0");
                    assert.StrictEqual(selection.IsCollapsed, true, "empty: IsCollapsed is true");
                    assert.StrictEqual(selection.AnchorNode, null, "empty: AnchorNode is null");
                    assert.StrictEqual(selection.FocusNode, null, "empty: FocusNode is null");
                    assert.Throws(() => selection.GetRangeAt(0), e => SelectionBindingsTests.IsIndexSizeError(e), "empty: GetRangeAt(0) throws IndexSizeError");

                    selection.SetBaseAndExtent(first, 0, first, 1);
                    selection.Collapse(second, 2);
                    assert.StrictEqual(selection.RangeCount, 1, "caret: RangeCount is 1");
                    assert.StrictEqual(selection.IsCollapsed, true, "caret: IsCollapsed is true");
                    assert.StrictEqual(selection.AnchorNode, second, "caret: AnchorNode moved to the other node");
                    assert.StrictEqual(selection.FocusNode, second, "caret: FocusNode");
                    assert.StrictEqual(selection.AnchorOffset, 2, "caret: AnchorOffset");
                    assert.StrictEqual(selection.FocusOffset, 2, "caret: FocusOffset");

                    selection.Collapse(null, 0);
                    assert.StrictEqual(selection.RangeCount, 0, "Collapse(null, 0) clears the selection");
                }
                finally
                {
                    selection.RemoveAllRanges();
                }
            }
            finally
            {
                host.Remove();
            }
        }

        [Test]
        public static void SetBaseAndExtentKeepsBackwardDirection(Assert assert)
        {
            var host = SelectionBindingsTests.AttachTwoTexts();
            try
            {
                var first = host.FirstChild.FirstChild;
                var second = host.LastChild.FirstChild;
                var selection = Window.Instance.Document.GetSelection();
                try
                {
                    selection.SetBaseAndExtent(second, 4, first, 2);

                    assert.StrictEqual(selection.AnchorNode, second, "AnchorNode is the later node");
                    assert.StrictEqual(selection.AnchorOffset, 4, "AnchorOffset");
                    assert.StrictEqual(selection.FocusNode, first, "FocusNode is the earlier node");
                    assert.StrictEqual(selection.FocusOffset, 2, "FocusOffset");
                    var range = selection.GetRangeAt(0);
                    assert.StrictEqual(range.StartContainer, first, "the range starts at the focus node");
                    assert.StrictEqual(range.StartOffset, 2, "range start offset");
                    assert.StrictEqual(range.EndContainer, second, "the range ends at the anchor node");
                    assert.StrictEqual(range.EndOffset, 4, "range end offset");
                }
                finally
                {
                    selection.RemoveAllRanges();
                }
            }
            finally
            {
                host.Remove();
            }
        }

        [Test]
        public static void RangeBoundaryOperations(Assert assert)
        {
            // host > [b > "hello", i > "world"]; element offsets count children.
            var host = SelectionBindingsTests.AttachTwoTexts();
            try
            {
                var bold = host.FirstChild;
                var italic = host.LastChild;

                var range = new DomRange();
                assert.StrictEqual(range.Collapsed, true, "a new range is collapsed");

                range.SetStart(host, 1);
                range.SetEnd(host, 2);
                assert.StrictEqual(range.StartContainer, host, "SetStart node");
                assert.StrictEqual(range.StartOffset, 1, "SetStart offset");
                assert.StrictEqual(range.EndContainer, host, "SetEnd node");
                assert.StrictEqual(range.EndOffset, 2, "SetEnd offset");

                range.SetEnd(italic.FirstChild, 3);
                assert.StrictEqual(range.StartContainer, host, "SetEnd leaves the start node");
                assert.StrictEqual(range.StartOffset, 1, "SetEnd leaves the start offset");
                assert.StrictEqual(range.EndContainer, italic.FirstChild, "SetEnd moved the end into the text");
                assert.StrictEqual(range.EndOffset, 3, "SetEnd moved the end offset");
                assert.StrictEqual(range.CommonAncestorContainer, host, "CommonAncestorContainer");

                range.SelectNode(italic);
                assert.StrictEqual(range.StartContainer, host, "SelectNode: start is in the parent");
                assert.StrictEqual(range.StartOffset, 1, "SelectNode: before the node");
                assert.StrictEqual(range.EndContainer, host, "SelectNode: end is in the parent");
                assert.StrictEqual(range.EndOffset, 2, "SelectNode: after the node");

                range.SelectNodeContents(bold);
                assert.StrictEqual(range.StartContainer, bold, "SelectNodeContents: start is in the node");
                assert.StrictEqual(range.StartOffset, 0, "SelectNodeContents: start offset");
                assert.StrictEqual(range.EndContainer, bold, "SelectNodeContents: end is in the node");
                assert.StrictEqual(range.EndOffset, 1, "SelectNodeContents: end is the child count");
                assert.StrictEqual(range.CommonAncestorContainer, bold, "SelectNodeContents: common ancestor");

                // A range across two text nodes, so each boundary has its own container.
                var helloText = bold.FirstChild;
                var worldText = italic.FirstChild;
                range.SetStart(helloText, 1);
                range.SetEnd(worldText, 3);

                var toStart = range.CloneRange();
                assert.StrictEqual(toStart.StartContainer, helloText, "CloneRange copies the start node");
                assert.StrictEqual(toStart.StartOffset, 1, "CloneRange copies the start offset");
                assert.StrictEqual(toStart.EndContainer, worldText, "CloneRange copies the end node");
                assert.StrictEqual(toStart.EndOffset, 3, "CloneRange copies the end offset");
                assert.StrictEqual(toStart.Collapsed, false, "the clone spans two nodes");

                toStart.Collapse(true);
                assert.StrictEqual(toStart.Collapsed, true, "Collapse(true) collapses");
                assert.StrictEqual(toStart.EndContainer, helloText, "Collapse(true) moves the end node to the start node");
                assert.StrictEqual(toStart.EndOffset, 1, "Collapse(true) moves the end offset to the start offset");

                var toEnd = range.CloneRange();
                toEnd.Collapse(false);
                assert.StrictEqual(toEnd.Collapsed, true, "Collapse(false) collapses");
                assert.StrictEqual(toEnd.StartContainer, worldText, "Collapse(false) moves the start node to the end node");
                assert.StrictEqual(toEnd.StartOffset, 3, "Collapse(false) moves the start offset to the end offset");

                assert.StrictEqual(range.StartContainer, helloText, "the original keeps its start node");
                assert.StrictEqual(range.StartOffset, 1, "the original keeps its start offset");
                assert.StrictEqual(range.EndContainer, worldText, "the original keeps its end node");
                assert.StrictEqual(range.EndOffset, 3, "the original keeps its end offset");
                assert.StrictEqual(range.Collapsed, false, "the original is not collapsed");
            }
            finally
            {
                host.Remove();
            }
        }

        // Two scrollers, each with an input below its fold. A plain Focus() scrolls its
        // scroller; Focus with PreventScroll must leave the other at 0 while still taking
        // focus. ScrollTop is read through the batched LayoutBatcher (ADR 0015).
        [Test]
        public static void FocusWithPreventScrollTakesFocusWithoutScrolling(Assert assert)
        {
            var doc = Window.Instance.Document;
            var plainScroller = SelectionBindingsTests.AttachScrollerWithInput();
            var keptScroller = SelectionBindingsTests.AttachScrollerWithInput();

            // Every path (reads done, a read rejected, a throw, or no answer) ends here once.
            var finish = AsyncTestFinisher.Start(assert, "the ScrollTop reads", () =>
            {
                try
                {
                    plainScroller.Remove();
                }
                finally
                {
                    keptScroller.Remove();
                }
            });

            try
            {
                var keptInput = (Element)keptScroller.ChildNodes[1];
                var plainInput = (Element)plainScroller.ChildNodes[1];

                keptInput.Focus(new FocusOptions { PreventScroll = true });
                assert.StrictEqual(doc.ActiveElement, keptInput, "Focus with PreventScroll takes focus");
                plainInput.Focus();
                assert.StrictEqual(doc.ActiveElement, plainInput, "plain Focus takes focus");

                // LayoutBatcherTests leave their fake timer installed; read with the real one.
                LayoutBatcher.Reset();
                Promise<double>.All(
                    LayoutBatcher.ReadDoubleAsync(keptScroller, e => e.ScrollTop),
                    LayoutBatcher.ReadDoubleAsync(plainScroller, e => e.ScrollTop))
                    .Then<object>(
                        tops =>
                        {
                            try
                            {
                                assert.StrictEqual(tops[0], 0.0, "Focus with PreventScroll leaves ScrollTop at 0");
                                assert.IsTrue(tops[1] > 0, "plain Focus scrolls the input into view (ScrollTop " + tops[1] + ")");
                            }
                            finally
                            {
                                finish();
                            }
                        },
                        error =>
                        {
                            assert.IsTrue(false, "a ScrollTop read failed: " + error);
                            finish();
                        });
            }
            catch (Exception ex)
            {
                assert.IsTrue(false, "the focus test threw: " + ex.Message);
                finish();
            }
        }

        // host > [b > "hello", i > "world"], attached so the selection can hold it.
        private static Element AttachTwoTexts()
        {
            var doc = Window.Instance.Document;
            var host = doc.CreateElement("div");
            var bold = doc.CreateElement("b");
            bold.TextContent = "hello";
            var italic = doc.CreateElement("i");
            italic.TextContent = "world";
            host.AppendChild(bold);
            host.AppendChild(italic);
            doc.Body.AppendChild(host);
            return host;
        }

        // A 100px scroller: a 500px spacer, then an input, then another spacer.
        private static Element AttachScrollerWithInput()
        {
            var doc = Window.Instance.Document;
            var scroller = doc.CreateElement("div");
            scroller.SetAttribute("style", "position:fixed;top:0;left:0;width:100px;height:100px;overflow:auto;");
            var before = doc.CreateElement("div");
            before.SetAttribute("style", "height:500px;");
            var input = doc.CreateElement("input");
            var after = doc.CreateElement("div");
            after.SetAttribute("style", "height:500px;");
            scroller.AppendChild(before);
            scroller.AppendChild(input);
            scroller.AppendChild(after);
            doc.Body.AppendChild(scroller);
            return scroller;
        }

        [Script("return e != null && e.name === 'IndexSizeError';")]
        private static extern bool IsIndexSizeError(object e);
    }
}
