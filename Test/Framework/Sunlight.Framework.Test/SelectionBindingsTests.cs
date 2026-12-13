//-----------------------------------------------------------------------
// <copyright file="SelectionBindingsTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Sunlight.Framework.Test
{
    using System;
    using System.Web.Html;
    using SunlightUnit;

    /// <summary>
    /// #239: Selection, Range and focus options, driven against the real document.
    /// </summary>
    [TestFixture]
    public class SelectionBindingsTests
    {
        [Test]
        public static void AddRangeSelectsAndReadsBack(Assert assert)
        {
            var doc = Window.Instance.Document;
            var host = SelectionBindingsTests.AttachText("hello world");
            var text = host.FirstChild;
            try
            {
                var range = doc.CreateRange();
                range.SetStart(text, 1);
                range.SetEnd(text, 5);
                var selection = doc.GetSelection();
                selection.RemoveAllRanges();
                selection.AddRange(range);

                assert.StrictEqual(selection.RangeCount, 1, "RangeCount");
                assert.StrictEqual(selection.AnchorNode, text, "AnchorNode");
                assert.StrictEqual(selection.AnchorOffset, 1, "AnchorOffset");
                assert.StrictEqual(selection.FocusNode, text, "FocusNode");
                assert.StrictEqual(selection.FocusOffset, 5, "FocusOffset");
                assert.StrictEqual(selection.IsCollapsed, false, "IsCollapsed");
                var read = selection.GetRangeAt(0);
                assert.StrictEqual(read.StartOffset, 1, "GetRangeAt start");
                assert.StrictEqual(read.EndOffset, 5, "GetRangeAt end");
                assert.StrictEqual(read.StartContainer, text, "StartContainer");

                selection.RemoveAllRanges();
                assert.StrictEqual(selection.RangeCount, 0, "RemoveAllRanges clears it");
            }
            finally
            {
                host.Remove();
            }
        }

        [Test]
        public static void SetBaseAndExtentKeepsBackwardDirection(Assert assert)
        {
            var host = SelectionBindingsTests.AttachText("hello world");
            var text = host.FirstChild;
            try
            {
                var selection = Window.Instance.Document.GetSelection();
                selection.SetBaseAndExtent(text, 8, text, 2);

                assert.StrictEqual(selection.AnchorOffset, 8, "AnchorOffset stays after the focus");
                assert.StrictEqual(selection.FocusOffset, 2, "FocusOffset");
                var range = selection.GetRangeAt(0);
                assert.StrictEqual(range.StartOffset, 2, "the range runs forward");
                assert.StrictEqual(range.EndOffset, 8, "range end");

                selection.Collapse(text, 3);
                assert.StrictEqual(selection.IsCollapsed, true, "Collapse makes a caret");
                assert.StrictEqual(selection.FocusOffset, 3, "caret offset");
            }
            finally
            {
                Window.Instance.Document.GetSelection().RemoveAllRanges();
                host.Remove();
            }
        }

        [Test]
        public static void NewRangeSelectsNodeContents(Assert assert)
        {
            var host = SelectionBindingsTests.AttachText("abc");
            try
            {
                var range = new DomRange();
                assert.StrictEqual(range.Collapsed, true, "a new range is collapsed");
                range.SelectNodeContents(host);
                assert.StrictEqual(range.StartContainer, host, "StartContainer");
                assert.StrictEqual(range.EndOffset, 1, "EndOffset is the child count");
                assert.StrictEqual(range.CommonAncestorContainer, host, "CommonAncestorContainer");

                var copy = range.CloneRange();
                copy.Collapse(true);
                assert.StrictEqual(copy.Collapsed, true, "Collapse(true)");
                assert.StrictEqual(range.Collapsed, false, "CloneRange made a copy");
            }
            finally
            {
                host.Remove();
            }
        }

        [Test]
        public static void FocusWithOptionsFocusesTheElement(Assert assert)
        {
            var doc = Window.Instance.Document;
            var input = doc.CreateElement("input");
            doc.Body.AppendChild(input);
            try
            {
                input.Focus(new FocusOptions { PreventScroll = true });
                assert.StrictEqual(doc.ActiveElement, input, "the input has focus");
            }
            finally
            {
                input.Remove();
            }
        }

        private static Element AttachText(string text)
        {
            var host = Window.Instance.Document.CreateElement("div");
            host.TextContent = text;
            Window.Instance.Document.Body.AppendChild(host);
            return host;
        }
    }
}
