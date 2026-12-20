//-----------------------------------------------------------------------
// <copyright file="DomBindingsTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Sunlight.Framework.Test
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;
    using System.Web;
    using System.Web.Html;
    using System.Web.Html.Graphics;
    using SunlightUnit;

    /// <summary>
    /// Browser API bindings from #139 and Node.moveBefore from #138.
    /// FileSystemEntry needs a real drop, so only its feature check runs here.
    /// </summary>
    [TestFixture]
    public class DomBindingsTests
    {
        [Test]
        public static void ClosestFindsAncestorOrNull(Assert assert)
        {
            var doc = Window.Instance.Document;
            var outer = doc.CreateElement("div");
            outer.SetAttribute("class", "outer");
            var inner = doc.CreateElement("span");
            outer.AppendChild(inner);

            assert.StrictEqual(inner.Closest("div.outer"), outer, "closest finds the ancestor");
            assert.StrictEqual(inner.Closest("span"), inner, "closest includes the element itself");
            assert.StrictEqual(inner.Closest(".missing"), null, "closest returns null when none match");
        }

        [Test]
        public static void UrlSearchParamsReadsAndWrites(Assert assert)
        {
            var query = new URLSearchParams("?a=1&b=2&a=3");
            assert.StrictEqual(query.Get("a"), "1", "Get returns the first value");
            assert.StrictEqual(query.Get("zz"), null, "Get returns null when missing");
            var all = query.GetAll("a");
            assert.StrictEqual(all.Length, 2, "GetAll returns every value");
            assert.StrictEqual(all[1], "3", "GetAll keeps order");
            assert.IsTrue(query.Has("b"), "Has finds a name");

            query.Set("b", "x");
            query.Append("c", "y z");
            query.Delete("a");
            assert.StrictEqual(query.ToString(), "b=x&c=y+z", "ToString serializes");

            var empty = new URLSearchParams();
            assert.StrictEqual(empty.ToString(), "", "empty ctor");
        }

        // #158
        [Test]
        public static void UrlParsesAndResolvesAgainstBase(Assert assert)
        {
            var url = new URL("/a/b?x=1#h", "https://example.com:8443/root");
            assert.StrictEqual(url.Href, "https://example.com:8443/a/b?x=1#h", "Href");
            assert.StrictEqual(url.Origin, "https://example.com:8443", "Origin");
            assert.StrictEqual(url.Protocol, "https:", "Protocol");
            assert.StrictEqual(url.Host, "example.com:8443", "Host");
            assert.StrictEqual(url.Hostname, "example.com", "Hostname");
            assert.StrictEqual(url.Port, "8443", "Port");
            assert.StrictEqual(url.Pathname, "/a/b", "Pathname");
            assert.StrictEqual(url.Search, "?x=1", "Search");
            assert.StrictEqual(url.Hash, "#h", "Hash");
            assert.StrictEqual(url.SearchParams.Get("x"), "1", "SearchParams");

            assert.StrictEqual(new URL("https://a.test/p").Pathname, "/p", "one-argument form");
            assert.Equal(DomBindingsTests.IsBrowserRefusal(delegate { new URL("not a url"); }), true, "an invalid URL throws");
            assert.IsTrue(URL.HasCreateObjectURL, "the static members still work");
            assert.IsTrue(URL.CreateObjectURL(DomBindingsTests.MakeFile("url.txt")).StartsWith("blob:"), "the static call works");

            assert.StrictEqual(new URL("child", "https://a.test/dir/").Href, "https://a.test/dir/child", "path-relative input");
            assert.StrictEqual(new URL("", "https://a.test/dir/").Href, "https://a.test/dir/", "empty input");
        }

        // #158: no pointer is active here, so capture must reach the browser and be refused.
        [Test]
        public static void PointerCaptureReachesTheBrowser(Assert assert)
        {
            var element = Window.Instance.Document.CreateElement("div");
            Window.Instance.Document.Body.AppendChild(element);
            assert.StrictEqual(element.HasPointerCapture(999), false, "no capture yet");
            assert.Equal(DomBindingsTests.IsBrowserRefusal(delegate { element.SetPointerCapture(999); }), true, "SetPointerCapture");
            assert.Equal(DomBindingsTests.IsBrowserRefusal(delegate { element.ReleasePointerCapture(999); }), true, "ReleasePointerCapture");
            element.Remove();
        }

        // #158: a pointer is only active during a real press, so the test runners click
        // this fixture (run-qunit.mjs and run-tests.js). By hand, click the gray box.
        [Test]
        public static void PointerCaptureHoldsAndReleasesDuringRealPress(Assert assert)
        {
            var done = assert.Async(1);
            var doc = Window.Instance.Document;
            var element = doc.CreateElement("div");
            element.SetAttribute("id", "pointer-capture-fixture");
            element.SetAttribute("style", "position:fixed;top:0;left:0;width:100px;height:100px;z-index:9999;background:#ccc;");
            var uncaptured = doc.CreateElement("div");
            doc.Body.AppendChild(element);
            doc.Body.AppendChild(uncaptured);

            bool finished = false;
            Action finish = () =>
            {
                if (finished)
                {
                    return;
                }

                finished = true;
                element.Remove();
                uncaptured.Remove();
                done();
            };

            Action<Element, ElementEvent> onPress = (e, evt) =>
            {
                try
                {
                    int id = evt.PointerId;
                    element.SetPointerCapture(id);
                    assert.StrictEqual(element.HasPointerCapture(id), true, "captured after set");

                    uncaptured.ReleasePointerCapture(id);
                    assert.StrictEqual(uncaptured.HasPointerCapture(id), false, "the other element never had it");
                    assert.StrictEqual(element.HasPointerCapture(id), true, "releasing elsewhere leaves the capture");

                    element.ReleasePointerCapture(id);
                    assert.StrictEqual(element.HasPointerCapture(id), false, "released");
                }
                finally
                {
                    finish();
                }
            };

            element.Bind("pointerdown", onPress);

            // Without a click the test fails instead of hanging the suite.
            Globals.SetTimeout(() =>
            {
                if (!finished)
                {
                    assert.IsTrue(false, "no real pointerdown arrived; click the gray box");
                    finish();
                }
            }, 15000);
        }

        // #158: the id that SetPointerCapture needs.
        [Test]
        public static void PointerEventHandsPointerId(Assert assert)
        {
            var element = Window.Instance.Document.CreateElement("div");
            int pointerId = 0;
            Action<Element, ElementEvent> handler = (e, evt) => { pointerId = evt.PointerId; };
            element.Bind("pointerdown", handler);
            element.DispatchEvent(DomBindingsTests.MakePointerEvent("pointerdown", 7));
            assert.StrictEqual(pointerId, 7, "PointerId");
        }

        // #158: only pointer events carry an id, so a change event reads undefined, not 0.
        [Test]
        public static void NonPointerEventHasNoPointerId(Assert assert)
        {
            var element = Window.Instance.Document.CreateElement("input");
            bool handled = false;
            bool noId = false;
            Action<Element, ElementEvent> handler = (e, evt) =>
            {
                handled = true;
                noId = object.IsNullOrUndefined(evt.PointerId);
            };

            element.Bind("change", handler);
            element.DispatchEvent(DomBindingsTests.MakeMutableEvent("change"));
            assert.StrictEqual(handled, true, "the handler ran");
            assert.StrictEqual(noId, true, "PointerId is undefined");
        }

        [Test]
        public static void MatchMediaReportsAndRaisesChange(Assert assert)
        {
            var mql = Window.Instance.MatchMedia("(min-width: 1px)");
            assert.StrictEqual(mql.Matches, true, "Matches is true for min-width 1px");
            assert.StrictEqual(mql.Media, "(min-width: 1px)", "Media echoes the query");
            assert.StrictEqual(Window.Instance.MatchMedia("(max-width: 1px)").Matches, false, "Matches is false for max-width 1px");

            int calls = 0;
            Action<MediaQueryList, MediaQueryListEvent> onChange = (list, evt) => { calls++; };
            mql.OnChange += onChange;
            mql.DispatchEvent(DomBindingsTests.MakeEvent("change"));
            mql.OnChange -= onChange;
            mql.DispatchEvent(DomBindingsTests.MakeEvent("change"));
            assert.StrictEqual(calls, 1, "OnChange subscribes and unsubscribes on 'change'");
        }

        [Test]
        public static void WindowKeyDownHandsTypedKeyEvent(Assert assert)
        {
            string key = null;
            string code = null;
            bool ctrl = false;
            Action<Window, ElementEvent> onKeyDown = (w, evt) =>
            {
                key = evt.Key;
                code = evt.Code;
                ctrl = evt.CtrlKey;
            };

            Window.Instance.OnKeyDown += onKeyDown;
            Window.Instance.DispatchEvent(DomBindingsTests.MakeKeyboardEvent("keydown", new KeyInit { Key = "k", Code = "KeyK", CtrlKey = true }));
            Window.Instance.OnKeyDown -= onKeyDown;

            assert.StrictEqual(key, "k", "Key");
            assert.StrictEqual(code, "KeyK", "Code");
            assert.StrictEqual(ctrl, true, "CtrlKey");

            int upCalls = 0;
            Action<Window, ElementEvent> onKeyUp = (w, evt) => { upCalls++; };
            Window.Instance.OnKeyUp += onKeyUp;
            Window.Instance.DispatchEvent(DomBindingsTests.MakeKeyboardEvent("keyup", new KeyInit { Key = "k", Code = "KeyK", CtrlKey = true }));
            Window.Instance.OnKeyUp -= onKeyUp;
            assert.StrictEqual(upCalls, 1, "OnKeyUp listens to 'keyup'");
        }

        [Test]
        public static void WindowUnhandledRejectionHandsReason(Assert assert)
        {
            object reason = null;
            Action<Window, PromiseRejectionEvent> onRejection = (w, evt) =>
            {
                reason = evt.Reason;
                evt.PreventDefault();
            };

            Window.Instance.OnUnhandledRejection += onRejection;
            Window.Instance.DispatchEvent(DomBindingsTests.MakeRejectionEvent(new RejectionInit { Promise = Promise.Resolve<int>(0), Reason = "boom", Cancelable = true }));
            Window.Instance.OnUnhandledRejection -= onRejection;

            assert.StrictEqual(reason, (object)"boom", "Reason");
        }

        // #162
        [Test]
        public static void WindowMessageHandsTypedMessageEvent(Assert assert)
        {
            object data = null;
            string origin = null;
            int calls = 0;
            Action<Window, System.Web.Html.MessageEvent> onMessage = (w, evt) =>
            {
                calls++;
                data = evt.Data;
                origin = evt.Origin;
            };

            Window.Instance.OnMessage += onMessage;
            Window.Instance.DispatchEvent(DomBindingsTests.MakeMessageEvent("hi", "https://a.test"));
            Window.Instance.OnMessage -= onMessage;
            Window.Instance.DispatchEvent(DomBindingsTests.MakeMessageEvent("again", "https://a.test"));

            assert.StrictEqual(calls, 1, "OnMessage listens to 'message' and unsubscribes");
            assert.StrictEqual(data, (object)"hi", "Data");
            assert.StrictEqual(origin, "https://a.test", "Origin");
        }

        // #171: a paste handler reads the event's own data, as the issue's repro does.
        [Test]
        public static void PasteHandlerReadsClipboardData(Assert assert)
        {
            var element = Window.Instance.Document.CreateElement("div");
            string text = null;
            string html = null;
            Action<Element, ElementEvent> onPaste = (e, evt) =>
            {
                evt.PreventDefault();
                var data = ((ClipboardEvent)evt).ClipboardData;
                text = data.GetData("text/plain");
                html = data.GetData("text/html");
            };
            element.Bind("paste", onPaste);

            var pasted = new DataTransfer();
            pasted.SetData("text/plain", "plain");
            pasted.SetData("text/html", "<b>bold</b>");
            bool notCanceled = element.DispatchEvent(DomBindingsTests.MakeClipboardEvent("paste", pasted));

            assert.StrictEqual(text, "plain", "text/plain");
            assert.StrictEqual(html, "<b>bold</b>", "text/html");
            assert.StrictEqual(notCanceled, false, "PreventDefault cancels the paste");

            bool noData = false;
            Action<Element, ElementEvent> onCopy = (e, evt) => { noData = ((ClipboardEvent)evt).ClipboardData == null; };
            element.Bind("copy", onCopy);
            element.DispatchEvent(DomBindingsTests.MakeBareClipboardEvent("copy"));
            assert.StrictEqual(noData, true, "a synthetic event made without data has none");
        }

        // #162
        [Test]
        public static void IFrameNameAndLoad(Assert assert)
        {
            var frame = (IFrameElement)Window.Instance.Document.CreateElement("iframe");
            frame.Name = "app-frame";
            assert.StrictEqual(frame.GetAttribute("name"), "app-frame", "Name writes the attribute");
            assert.StrictEqual(frame.Name, "app-frame", "Name reads back");

            int loads = 0;
            Action<IFrameElement, ElementEvent> onLoad = (f, evt) => { loads++; };
            frame.OnLoad += onLoad;
            frame.DispatchEvent(DomBindingsTests.MakeMutableEvent("load"));
            frame.OnLoad -= onLoad;
            frame.DispatchEvent(DomBindingsTests.MakeMutableEvent("load"));
            assert.StrictEqual(loads, 1, "OnLoad listens to 'load' and unsubscribes");
        }

        // #162
        [Test]
        public static void StyleSetsCustomProperties(Assert assert)
        {
            var element = Window.Instance.Document.CreateElement("div");
            element.Style.SetProperty("--awb-width", "240px");
            assert.StrictEqual(element.Style.GetPropertyValue("--awb-width"), "240px", "a custom property is set");
            element.Style.SetProperty("color", "red", "important");
            assert.StrictEqual(element.Style.GetPropertyValue("color"), "red", "a priority is accepted");
            assert.StrictEqual(PropertyPriority(element.Style, "color"), "important", "the priority is set");
            element.Style.SetProperty("color", "red", "");
            assert.StrictEqual(PropertyPriority(element.Style, "color"), "", "an empty priority clears it");
            assert.StrictEqual(element.Style.RemoveProperty("--awb-width"), "240px", "RemoveProperty returns the old value");
            assert.StrictEqual(element.Style.GetPropertyValue("--awb-width"), "", "the property is gone");
        }

        // #162
        [Test]
        public static void DocumentVisibilityAndUrlCredentials(Assert assert)
        {
            var document = Window.Instance.Document;
            assert.StrictEqual(document.Hidden, document.VisibilityState == "hidden", "Hidden matches VisibilityState");
            assert.IsTrue(document.VisibilityState == "visible" || document.VisibilityState == "hidden", "VisibilityState");

            var url = new URL("https://user:pw@a.test/");
            assert.StrictEqual(url.Username, "user", "Username");
            assert.StrictEqual(url.Password, "pw", "Password");
            assert.StrictEqual(new URL("https://a.test/").Username, "", "no user info");
            assert.StrictEqual(new URL("https://a.test/").Password, "", "no password without user info");
            assert.StrictEqual(new URL("https://user@a.test/").Password, "", "no password with a user only");
        }

        // #165: an element type with no HTML* script name compiles to a global that no browser has.
        [Test]
        public static void ElementTypesMapToBrowserConstructors(Assert assert)
        {
            CheckConstructor(assert, "a", "AnchorElement", () => typeof(AnchorElement));
            CheckConstructor(assert, "area", "AreaElement", () => typeof(AreaElement));
            CheckConstructor(assert, "audio", "AudioElement", () => typeof(AudioElement));
            CheckConstructor(assert, "canvas", "CanvasElement", () => typeof(CanvasElement));
            CheckConstructor(assert, "input", "CheckBoxElement", () => typeof(CheckBoxElement));
            CheckConstructor(assert, "div", "DivElement", () => typeof(DivElement));
            CheckConstructor(assert, "input", "FileInputElement", () => typeof(FileInputElement));
            CheckConstructor(assert, "form", "FormElement", () => typeof(FormElement));
            CheckConstructor(assert, "iframe", "IFrameElement", () => typeof(IFrameElement));
            CheckConstructor(assert, "img", "ImageElement", () => typeof(ImageElement));
            CheckConstructor(assert, "input", "InputElement", () => typeof(InputElement));
            CheckConstructor(assert, "map", "MapElement", () => typeof(MapElement));
            CheckConstructor(assert, "option", "OptionElement", () => typeof(OptionElement));
            CheckConstructor(assert, "script", "ScriptElement", () => typeof(ScriptElement));
            CheckConstructor(assert, "select", "SelectElement", () => typeof(SelectElement));
            CheckConstructor(assert, "source", "SourceElement", () => typeof(SourceElement));
            CheckConstructor(assert, "td", "TableCellElement", () => typeof(TableCellElement));
            CheckConstructor(assert, "th", "TableCellElement", () => typeof(TableCellElement));
            CheckConstructor(assert, "table", "TableElement", () => typeof(TableElement));
            CheckConstructor(assert, "tr", "TableRowElement", () => typeof(TableRowElement));
            CheckConstructor(assert, "tbody", "TableSectionElement", () => typeof(TableSectionElement));
            CheckConstructor(assert, "textarea", "TextAreaElement", () => typeof(TextAreaElement));
            CheckConstructor(assert, "input", "TextElement", () => typeof(TextElement));
            CheckConstructor(assert, "video", "VideoElement", () => typeof(VideoElement));
        }

        // #165: the bundle creates a literal new List<TextAreaElement>() type while it loads, so a
        // bad name there stops every test. The generic method reads the name inside this test.
        [Test]
        public static void ListsOfElementTypesHoldElements(Assert assert)
        {
            CheckList(assert, "input", "InputElement", () => ListHolding<InputElement>("input"));
            CheckList(assert, "textarea", "TextAreaElement", () => ListHolding<TextAreaElement>("textarea"));
            CheckList(assert, "table", "TableElement", () => ListHolding<TableElement>("table"));
        }

        // An element type has no type id of its own, and lists of two of them are two types (PR #172).
        [Test]
        public static void ListsOfElementTypesAreTheirOwnTypes(Assert assert)
        {
            object list = new List<TextAreaElement>();
            assert.IsTrue(list is List<TextAreaElement>, "List<TextAreaElement> is itself");
            assert.IsTrue(!(list is List<TableElement>), "List<TextAreaElement> is not List<TableElement>");
            assert.IsTrue(!(list is List<Element>), "List<TextAreaElement> is not List<Element>");
            assert.IsTrue(IsListOf<TextAreaElement>(list), "a generic method sees the same type");
            assert.IsTrue(!IsListOf<TableElement>(list), "a generic method sees the other type");
            assert.IsTrue(!IsListOf<InputElement>(new List<Element>()), "List<Element> is not List<InputElement>");
        }

        [Test]
        public static void ScrollIntoViewOptionsIsPlainObject(Assert assert)
        {
            var options = new ScrollIntoViewOptions
            {
                Block = ScrollLogicalPosition.Center,
                Inline = ScrollLogicalPosition.Nearest,
                Behavior = ScrollIntoViewBehavior.Auto,
            };

            assert.StrictEqual(
                DomBindingsTests.Stringify(options),
                "{\"block\":\"center\",\"inline\":\"nearest\",\"behavior\":\"auto\"}",
                "options emit as a plain object with browser key names");

            // A fixed 100px scroller over 1020px of content; the 20px target starts at 500px.
            // Centered, its middle (510) sits at the scroller's middle (50): scrollTop 460.
            // Start alignment would give 500, no scroll 0.
            var doc = Window.Instance.Document;
            var scroller = doc.CreateElement("div");
            scroller.SetAttribute("style",
                "position:fixed;top:0;left:0;width:100px;height:100px;overflow:auto;margin:0;padding:0;border:0;");
            var before = doc.CreateElement("div");
            before.SetAttribute("style", "margin:0;padding:0;border:0;height:500px;");
            var target = doc.CreateElement("div");
            target.SetAttribute("style", "margin:0;padding:0;border:0;height:20px;");
            var after = doc.CreateElement("div");
            after.SetAttribute("style", "margin:0;padding:0;border:0;height:500px;");
            scroller.AppendChild(before);
            scroller.AppendChild(target);
            scroller.AppendChild(after);
            doc.Body.AppendChild(scroller);
            target.ScrollIntoView(options);
            double scrollTop = scroller.ScrollTop;
            scroller.Remove();
            assert.StrictEqual(scrollTop, 460.0, "block: center centers the target in its scroller");
        }

        [Test]
        public static void MoveOrInsertBeforeMovesAndFallsBack(Assert assert)
        {
            var doc = Window.Instance.Document;

            // Connected: uses moveBefore when the browser has it.
            var host = doc.CreateElement("div");
            var a = doc.CreateElement("i");
            var b = doc.CreateElement("b");
            host.AppendChild(a);
            host.AppendChild(b);
            doc.Body.AppendChild(host);

            bool kept = Node.MoveOrInsertBefore(host, b, a);
            assert.StrictEqual(kept, Node.SupportsMoveBefore, "keeps state exactly when moveBefore exists");
            assert.StrictEqual(host.FirstChild, (Node)b, "node moved before the reference child");

            if (Node.SupportsMoveBefore)
            {
                host.MoveBefore(b, null);
                assert.StrictEqual(host.LastChild, (Node)b, "MoveBefore(node, null) moves to the end");
            }

            host.Remove();

            // Detached parent: falls back to insertBefore.
            var detached = doc.CreateElement("div");
            var c = doc.CreateElement("i");
            var d = doc.CreateElement("b");
            detached.AppendChild(c);
            detached.AppendChild(d);
            assert.StrictEqual(Node.MoveOrInsertBefore(detached, d, c), false, "detached parent falls back");
            assert.StrictEqual(detached.FirstChild, (Node)d, "fallback still moves the node");
        }

        [Test]
        public static void DataTransferTakesAnyMimeType(Assert assert)
        {
            var dt = new DataTransfer();
            dt.SetData("text/plain", "id-1");
            assert.StrictEqual(dt.GetData("text/plain"), "id-1", "string SetData/GetData");
            assert.StrictEqual(dt.Items.Length, 1, "Items lists the entry");
            assert.StrictEqual(dt.Items[0].Kind, "string", "item kind");
            assert.StrictEqual(dt.Items[0].Type, "text/plain", "item type");

            dt.ClearData("text/plain");
            assert.StrictEqual(dt.GetData("text/plain"), "", "string ClearData");

            dt.SetData(DataFormat.Text, "x");
            assert.StrictEqual(dt.GetData(DataFormat.Text), "x", "enum overload still works");

            assert.StrictEqual(
                DataTransferItem.SupportsGetAsEntry,
                DomBindingsTests.HasWebkitGetAsEntry(),
                "SupportsGetAsEntry matches the browser");
        }

        // #174: an autocomplete reads the word at the caret and moves the caret after a pick.
        [Test]
        public static void TextSelectionReadsAndMovesTheCaret(Assert assert)
        {
            var doc = Window.Instance.Document;
            var area = (TextAreaElement)doc.CreateElement("textarea");
            area.Value = "abcdef";
            area.SetSelectionRange(2, 2);
            assert.StrictEqual(area.SelectionStart, 2, "SetSelectionRange places the caret: start");
            assert.StrictEqual(area.SelectionEnd, 2, "SetSelectionRange places the caret: end");

            area.SetSelectionRange(1, 4, "backward");
            assert.StrictEqual(area.SelectionStart, 1, "a range: start");
            assert.StrictEqual(area.SelectionEnd, 4, "a range: end");
            assert.StrictEqual(area.SelectionDirection, "backward", "the direction argument");

            area.SetSelectionRange(1, 3);
            assert.StrictEqual(area.SelectionStart, 1, "a two-argument range: start");
            assert.StrictEqual(area.SelectionEnd, 3, "a two-argument range: end");

            area.SetSelectionRange(0, 2, "forward");
            assert.StrictEqual(area.SelectionStart, 0, "a forward range: start");
            assert.StrictEqual(area.SelectionEnd, 2, "a forward range: end");
            assert.StrictEqual(area.SelectionDirection, "forward", "the forward direction argument");

            area.SelectionDirection = "forward";
            area.SelectionStart = 3;
            area.SelectionEnd = 5;
            assert.StrictEqual(area.Value.Substring(area.SelectionStart.Value, area.SelectionEnd.Value - area.SelectionStart.Value), "de", "the setters move the selection");
            assert.StrictEqual(area.SelectionDirection, "forward", "SelectionDirection sets");

            area.SelectionDirection = "backward";
            assert.StrictEqual(area.SelectionDirection, "backward", "SelectionDirection sets backward");
            assert.StrictEqual(area.SelectionStart, 3, "a direction set keeps the start");
            assert.StrictEqual(area.SelectionEnd, 5, "a direction set keeps the end");

            var input = (InputElement)doc.CreateElement("input");
            input.Value = "hello";
            input.Select();
            assert.StrictEqual(input.SelectionStart, 0, "Select on an input: start");
            assert.StrictEqual(input.SelectionEnd, 5, "Select on an input: end");

            input.SetSelectionRange(1, 3);
            assert.StrictEqual(input.SelectionStart, 1, "a two-argument range on an input: start");
            assert.StrictEqual(input.SelectionEnd, 3, "a two-argument range on an input: end");

            input.SetSelectionRange(0, 4, "backward");
            assert.StrictEqual(input.SelectionStart, 0, "a backward range on an input: start");
            assert.StrictEqual(input.SelectionEnd, 4, "a backward range on an input: end");
            assert.StrictEqual(input.SelectionDirection, "backward", "the direction argument on an input");

            input.SelectionDirection = "forward";
            input.SelectionStart = 2;
            input.SelectionEnd = 4;
            assert.StrictEqual(input.SelectionStart, 2, "SelectionStart sets on an input");
            assert.StrictEqual(input.SelectionEnd, 4, "SelectionEnd sets on an input");
            assert.StrictEqual(input.Value.Substring(input.SelectionStart.Value, input.SelectionEnd.Value - input.SelectionStart.Value), "ll", "the setters move the selection on an input");
            assert.StrictEqual(input.SelectionDirection, "forward", "SelectionDirection sets on an input");

            input.SelectionDirection = "backward";
            assert.StrictEqual(input.SelectionDirection, "backward", "SelectionDirection sets backward on an input");

            // Email and number inputs have no selection: the browser reads null and throws on a set.
            foreach (string type in new[] { "email", "number" })
            {
                var noSelection = (InputElement)doc.CreateElement("input");
                noSelection.Type = type;
                noSelection.Value = type == "email" ? "a@b.c" : "12";
                assert.StrictEqual(noSelection.SelectionStart.HasValue, false, type + ": SelectionStart has no value");
                assert.StrictEqual(noSelection.SelectionEnd.HasValue, false, type + ": SelectionEnd has no value");
                assert.StrictEqual(noSelection.SelectionStart == null, true, type + ": SelectionStart is null");
                assert.Equal(DomBindingsTests.IsBrowserRefusal(delegate { noSelection.SelectionStart = 0; }), true, type + ": a set throws");
            }
        }

        [Test]
        public static void WebSocketTakesProtocolArray(Assert assert)
        {
            // A joined string "p1,p2" is not a valid protocol token and throws, so a
            // successful construction proves the array reached the browser as an array.
            var socket = new WebSocket(
                "ws://127.0.0.1:9/",
                NativeArray<string>.GetNativeArray(new string[] { "p1", "p2" }));
            assert.StrictEqual(socket.ReadyState, WebSocketReadyState.Connecting, "socket created");
            socket.Close();
            assert.StrictEqual(WebSocket.IsAvailable(), true, "IsAvailable is true where WebSocket exists");
        }

        [Test]
        public static void ClipboardIsWired(Assert assert)
        {
            var navigator = Window.Instance.Navigator;
            assert.StrictEqual(navigator.HasClipboard, navigator.Clipboard != null, "HasClipboard matches Clipboard");
            assert.IsTrue(navigator.HasClipboard, "clipboard exists on a localhost (secure) page");
        }

        // #239: the quality must reach toDataURL as a number. A boxed or wrapped
        // quality is ignored, and both encodings come out at the default quality.
        [Test]
        public static void DataUrlQualityChangesTheJpeg(Assert assert)
        {
            var canvas = (CanvasElement)Window.Instance.Document.CreateElement("canvas");
            canvas.Width = 64;
            canvas.Height = 64;
            var context = (CanvasContext2D)canvas.GetContext("2d");
            int seed = 7;
            for (int y = 0; y < 64; y++)
            {
                for (int x = 0; x < 64; x++)
                {
                    seed = (seed * 75 + 74) % 65537;
                    context.FillStyle = "rgb(" + (seed & 255) + "," + ((seed >> 8) & 255) + "," + ((x * 7 + y * 13) & 255) + ")";
                    context.FillRect(x, y, 1, 1);
                }
            }

            var low = canvas.GetDataUrl("image/jpeg", 0.1);
            var high = canvas.GetDataUrl("image/jpeg", 0.95);
            assert.IsTrue(low.StartsWith("data:image/jpeg"), "low quality is a jpeg");
            assert.IsTrue(high.Length > low.Length, "0.95 encodes larger than 0.1: " + high.Length + " vs " + low.Length);

            // #261: the params overload passes the quality as a number, not a wrapped array or a box.
            var paramsLow = canvas.GetDataUrl("image/jpeg", (object)0.1);
            var paramsHigh = canvas.GetDataUrl("image/jpeg", (object)0.95);
            assert.Equal(paramsLow, low, "params quality 0.1 matches the typed overload");
            assert.Equal(paramsHigh, high, "params quality 0.95 matches the typed overload");
            // Each of these comes out at the default quality if its unboxing is lost.
            assert.Equal(canvas.GetDataUrl("image/jpeg", (object)0.1f), canvas.GetDataUrl("image/jpeg", (double)0.1f),
                "a boxed float quality matches the typed overload");
            assert.Equal(canvas.GetDataUrl("image/jpeg", (object)0), canvas.GetDataUrl("image/jpeg", 0.0),
                "a boxed int quality matches the typed overload");
            assert.Equal(canvas.GetDataUrl("image/jpeg", 0.1, 0.95), low,
                "an extra argument after the quality is ignored");
            assert.Equal(canvas.GetDataUrl("image/jpeg", new object[0]), canvas.GetDataUrl("image/jpeg"), "no params is the default quality");
        }

        // #261: the transfer list reaches postMessage as a plain array, so the buffer moves.
        [Test]
        public static void PostMessageTransfersTheBuffer(Assert assert)
        {
            var buffer = DomBindingsTests.NewBuffer(8);
            Window.Instance.PostMessage("nscript-261-probe", "*", buffer);
            assert.Equal(DomBindingsTests.ByteLength(buffer), 0, "a transferred ArrayBuffer is detached");
        }

        [Script("return new @:ArrayBuffer(size);")]
        private static extern object NewBuffer(int size);

        [Script("return buffer.byteLength;")]
        private static extern int ByteLength(object buffer);

        [Test]
        public static void FileSystemEntryCallbacksBecomeTasks(Assert assert)
        {
            // Only a real drop yields entries, so a stand-in with the browser's
            // callback shape checks the callback-to-Task bridge.
            var done = assert.Async(2);
            var file = DomBindingsTests.MakeFile("a.txt");
            var fileEntry = (FileSystemFileEntry)(object)new FakeFileEntry
            {
                File = (success, error) => success(file),
            };
            DomBindingsTests.AsPromise(fileEntry.File()).Then(f =>
            {
                assert.StrictEqual(f, file, "File() resolves with the callback's file");
                done();
            });

            var child = new FakeFileEntry { Name = "child" };
            var batch = new NativeArray<FileSystemEntry>(0);
            batch.Push((FileSystemEntry)(object)child);
            var reader = (FileSystemDirectoryReader)(object)new FakeReader
            {
                ReadEntries = (success, error) => success(batch),
            };
            DomBindingsTests.AsPromise(reader.ReadEntries()).Then(entries =>
            {
                assert.StrictEqual(entries.Length, 1, "ReadEntries() resolves with the batch");
                assert.StrictEqual(entries[0].Name, "child", "entry name");
                done();
            });
        }

        // #215: the browser calls a FileReader handler with a ProgressEvent. The events give the
        // handler the reader and that event, as XMLHttpRequest's do.
        [Test]
        public static void FileReaderEventsGetTheReaderAndProgressEvent(Assert assert)
        {
            var done = assert.Async(2);
            var reader = new FileReader();
            var seen = "";
            reader.OnLoadStart += (r, e) => seen += r == reader && e.Total == 3 ? "start;" : "start?;";
            reader.OnProgress += (r, e) => seen += r == reader && e.Loaded == 3 ? "progress;" : "progress?;";
            reader.OnLoad += (r, e) =>
            {
                seen += r == reader && e.LengthComputable ? "load;" : "load?;";
                assert.StrictEqual((string)r.Result, "abc", "the reader holds the text");
            };
            reader.OnLoadEnd += (r, e) =>
            {
                assert.StrictEqual(seen + (r == reader ? "end" : "end?"), "start;progress;load;end", "each handler gets the reader and the event");
                done();
            };
            reader.ReadAsBinaryString(DomBindingsTests.MakeTextFile("a.txt", "abc"));

            var aborted = new FileReader();
            aborted.OnLoadStart += (r, e) => r.Abort();
            aborted.OnAbort += (r, e) =>
            {
                assert.StrictEqual(r, aborted, "OnAbort gets the reader");
                assert.IsTrue(DomBindingsTests.IsProgressEvent(e), "OnAbort gets the progress event");
                done();
            };
            aborted.ReadAsBinaryString(DomBindingsTests.MakeTextFile("b.txt", "abc"));
        }

        // The type is read inside the delegate, so one bad name does not hide the others.
        private static void CheckConstructor(Assert assert, string tag, string typeName, Func<Type> getType)
        {
            string message = typeName + " is the constructor of <" + tag + ">";
            try
            {
                object type = getType();
                assert.IsTrue(type == ConstructorOf(Window.Instance.Document.CreateElement(tag)), message);
            }
            catch (Exception ex)
            {
                assert.IsTrue(false, message + ": " + ex.Message);
            }
        }

        private static void CheckList(Assert assert, string tag, string typeName, Func<Element> readBack)
        {
            string message = "List<" + typeName + "> gives back the <" + tag + ">";
            try
            {
                assert.StrictEqual(readBack().TagName.ToLowerCase(), tag, message);
            }
            catch (Exception ex)
            {
                assert.IsTrue(false, message + ": " + ex.Message);
            }
        }

        private static bool IsListOf<T>(object list)
        {
            return list is List<T>;
        }

        private static Element ListHolding<T>(string tag) where T : Element
        {
            var list = new List<T>();
            list.Add((T)Window.Instance.Document.CreateElement(tag));
            return list[0];
        }

        [Script("return node.constructor;")]
        private static extern object ConstructorOf(Node node);

        [Script("return t;")]
        private static extern Promise<T> AsPromise<T>(System.Threading.Task<T> t);

        [Script("return new @:File([], name);")]
        private static extern File MakeFile(string name);

        [Script("return new @:File([text], name);")]
        private static extern File MakeTextFile(string name, string text);

        [Script("return e instanceof @:ProgressEvent;")]
        private static extern bool IsProgressEvent(object e);

        [Script("return new @:Event(name);")]
        private static extern Event MakeEvent(string name);

        [Script("return new @:MessageEvent('message', { data: data, origin: origin });")]
        private static extern Event MakeMessageEvent(object data, string origin);

        [Script("return new @:ClipboardEvent(name, { clipboardData: data, cancelable: true });")]
        private static extern MutableEvent MakeClipboardEvent(string name, DataTransfer data);

        [Script("return new @:ClipboardEvent(name);")]
        private static extern MutableEvent MakeBareClipboardEvent(string name);

        [Script("return new @:Event(name);")]
        private static extern MutableEvent MakeMutableEvent(string name);

        [Script("return style.getPropertyPriority(name);")]
        private static extern string PropertyPriority(Style style, string name);

        [Script("return new @:PointerEvent(name, { pointerId: id });")]
        private static extern MutableEvent MakePointerEvent(string name, int id);

        // True when the call threw and the method existed.
        private static bool IsBrowserRefusal(Action call)
        {
            try
            {
                call();
                return false;
            }
            catch (Exception ex)
            {
                return ex.Message.IndexOf("is not a function") < 0
                    && ex.Message.IndexOf("is not a constructor") < 0;
            }
        }

        // Init objects are typed C# objects, so the tests read like caller code.
        [Script("return new @:KeyboardEvent(name, init);")]
        private static extern Event MakeKeyboardEvent(string name, KeyInit init);

        // A resolved promise stands in: a real rejected one would itself be unhandled.
        [Script("return new @:PromiseRejectionEvent('unhandledrejection', init);")]
        private static extern Event MakeRejectionEvent(RejectionInit init);

        [Script("return @:JSON.stringify(o);")]
        private static extern string Stringify(object o);

        [Script("return typeof @:DataTransferItem.prototype.webkitGetAsEntry === 'function';")]
        private static extern bool HasWebkitGetAsEntry();

        [JsonType]
        private sealed class KeyInit
        {
            public extern string Key { get; set; }

            public extern string Code { get; set; }

            public extern bool CtrlKey { get; set; }
        }

        [JsonType]
        private sealed class RejectionInit
        {
            public extern Promise Promise { get; set; }

            public extern object Reason { get; set; }

            public extern bool Cancelable { get; set; }
        }

        [JsonType]
        private sealed class FakeFileEntry
        {
            public extern string Name { get; set; }

            public extern Action<Action<File>, Action<object>> File { get; set; }
        }

        [JsonType]
        private sealed class FakeReader
        {
            public extern Action<Action<NativeArray<FileSystemEntry>>, Action<object>> ReadEntries { get; set; }
        }
    }
}
