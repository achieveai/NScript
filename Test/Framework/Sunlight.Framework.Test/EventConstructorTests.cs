//-----------------------------------------------------------------------
// <copyright file="EventConstructorTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Sunlight.Framework.Test
{
    using System;
    using System.Web.Html;
    using SunlightUnit;

    /// <summary>
    /// #239: events built with the browser's constructors and init dictionaries, then
    /// dispatched, with no facade of the caller's own.
    /// </summary>
    [TestFixture]
    public class EventConstructorTests
    {
        [Test]
        public static void KeyboardEventReachesListenerWithKey(Assert assert)
        {
            var element = Window.Instance.Document.CreateElement("div");
            string key = null;
            bool ctrl = false;
            bool shift = false;
            bool alt = false;
            bool composing = false;
            int location = -1;
            Action<Element, ElementEvent> handler = (e, evt) =>
            {
                key = evt.Key;
                ctrl = evt.CtrlKey;
                shift = evt.ShiftKey;
                alt = evt.AltKey;
                composing = evt.IsComposing;
                location = ((KeyboardEvent)evt).Location;
            };
            element.Bind("keydown", handler);

            var keyDown = new KeyboardEvent("keydown", new KeyboardEventInit { Key = "a", CtrlKey = true, ShiftKey = true, AltKey = true, IsComposing = true, Location = 1, Bubbles = true, Cancelable = true });
            element.DispatchEvent(keyDown);

            assert.StrictEqual(key, "a", "Key");
            assert.StrictEqual(ctrl, true, "CtrlKey");
            assert.StrictEqual(shift, true, "ShiftKey");
            assert.StrictEqual(alt, true, "AltKey");
            assert.StrictEqual(composing, true, "IsComposing");
            assert.StrictEqual(location, 1, "Location");
            assert.StrictEqual(keyDown.Bubbles, true, "Bubbles");
            assert.StrictEqual(keyDown.Cancelable, true, "Cancelable");
            assert.IsTrue(EventConstructorTests.IsInstance(keyDown, "KeyboardEvent"), "a real KeyboardEvent");
        }

        [Test]
        public static void EventBubblesOnlyWhenInitSaysSo(Assert assert)
        {
            var doc = Window.Instance.Document;
            var parent = doc.CreateElement("div");
            var child = doc.CreateElement("span");
            parent.AppendChild(child);
            int parentCalls = 0;
            Action<Element, ElementEvent> handler = (e, evt) => { parentCalls++; };
            parent.Bind("ping", handler);

            var plain = new Event("ping");
            child.DispatchEvent(plain);
            assert.StrictEqual(parentCalls, 0, "new Event(type) does not bubble");
            assert.StrictEqual(plain.Type, "ping", "Type");

            child.DispatchEvent(new Event("ping", new EventInit { Bubbles = true }));
            assert.StrictEqual(parentCalls, 1, "Bubbles = true reaches the parent");
        }

        // One modifier at a time, so a ShiftKey bound to altKey (or the reverse) fails.
        [Test]
        public static void EachModifierReadsItsOwnKey(Assert assert)
        {
            assert.StrictEqual(
                EventConstructorTests.ModifiersSeen(new KeyboardEventInit { ShiftKey = true }),
                "ctrl=false shift=true alt=false",
                "a Shift-only keydown");
            assert.StrictEqual(
                EventConstructorTests.ModifiersSeen(new KeyboardEventInit { AltKey = true }),
                "ctrl=false shift=false alt=true",
                "an Alt-only keydown");
        }

        [Test]
        public static void ComposedReadsBackFromInit(Assert assert)
        {
            assert.StrictEqual(new Event("ping").Composed, false, "not composed by default");
            assert.StrictEqual(new Event("ping", new EventInit { Composed = true }).Composed, true, "Composed = true");
        }

        // ElementEvent flattens every event kind's members; on other kinds they are undefined.
        [Test]
        public static void OtherKindsMembersAreUndefined(Assert assert)
        {
            var element = Window.Instance.Document.CreateElement("div");
            bool composingEqualsFalse = true;
            bool notComposing = false;
            bool relatedIsNull = false;
            Action<Element, ElementEvent> handler = (e, evt) =>
            {
                composingEqualsFalse = evt.IsComposing == false;
                notComposing = !evt.IsComposing;
                relatedIsNull = evt.RelatedTarget == null;
            };
            element.Bind("ping", handler);
            element.DispatchEvent(new Event("ping"));

            // A mouse event has the member, so it is a real null there.
            object clickRelated = "unset";
            Action<Element, ElementEvent> onClick = (e, evt) => { clickRelated = evt.RelatedTarget; };
            element.Bind("click", onClick);
            element.DispatchEvent(new MouseEvent("click"));
            assert.StrictEqual(clickRelated, null, "RelatedTarget is null, not undefined, on a click");

            assert.StrictEqual(composingEqualsFalse, false, "IsComposing == false is false: it is undefined");
            assert.StrictEqual(notComposing, true, "!IsComposing is true");
            assert.StrictEqual(relatedIsNull, true, "RelatedTarget == null holds for undefined");
        }

        // A declaration pattern checks the native type; the event's name does not.
        [Test]
        public static void DeclarationPatternChecksNativeType(Assert assert)
        {
            Event named = new Event("beforeinput");
            Event real = new InputEvent("beforeinput", new InputEventInit { Data = "x" });
            assert.StrictEqual(named is InputEvent namedInput, false, "a plain Event named beforeinput is not an InputEvent");
            assert.StrictEqual(named is InputEvent, true, "a bare is only checks for null, so it is true");
            assert.StrictEqual(real is InputEvent realInput && realInput.Data == "x", true, "an InputEvent matches and binds");
        }

        [Test]
        public static void CanceledEventMakesDispatchReturnFalse(Assert assert)
        {
            var element = Window.Instance.Document.CreateElement("div");
            Action<Element, ElementEvent> handler = (e, evt) => evt.PreventDefault();
            element.Bind("keydown", handler);

            var canceled = new KeyboardEvent("keydown", new KeyboardEventInit { Cancelable = true });
            assert.StrictEqual(element.DispatchEvent(canceled), false, "a canceled cancelable event");
            var quiet = Window.Instance.Document.CreateElement("div");
            assert.StrictEqual(quiet.DispatchEvent(canceled), false, "an already canceled event returns false with no handler");
            assert.StrictEqual(canceled.Target, (object)quiet, "the redispatch reached the second element");
            assert.StrictEqual(quiet.DispatchEvent(new KeyboardEvent("keydown", new KeyboardEventInit { Cancelable = true })), true, "a fresh cancelable event that no handler cancels returns true");
            assert.StrictEqual(element.DispatchEvent(new KeyboardEvent("keydown")), true, "PreventDefault does nothing when not cancelable");
        }

        [Test]
        public static void MouseAndPointerEventsCarryInit(Assert assert)
        {
            var doc = Window.Instance.Document;
            var element = doc.CreateElement("div");
            var other = doc.CreateElement("p");
            int pointerId = 0;
            int button = -1;
            double clientX = 0;
            double clientY = 0;
            string pointerType = null;
            Element related = null;
            Action<Element, ElementEvent> onPointer = (e, evt) =>
            {
                pointerId = evt.PointerId;
                button = evt.Button;
                clientX = evt.ClientX;
                clientY = evt.ClientY;
                pointerType = ((PointerEvent)evt).PointerType;
            };
            Action<Element, ElementEvent> onOver = (e, evt) => { related = evt.RelatedTarget; };
            element.Bind("pointerdown", onPointer);
            element.Bind("mouseover", onOver);

            element.DispatchEvent(new PointerEvent("pointerdown", new PointerEventInit { PointerId = 7, Button = 2, ClientX = 12.5, ClientY = 34.25, PointerType = "pen" }));
            element.DispatchEvent(new MouseEvent("mouseover", new MouseEventInit { RelatedTarget = other, ShiftKey = true }));

            assert.StrictEqual(pointerId, 7, "PointerId");
            assert.StrictEqual(button, 2, "Button");
            assert.StrictEqual(clientX, 12.5, "ClientX");
            assert.StrictEqual(clientY, 34.25, "ClientY");
            assert.StrictEqual(pointerType, "pen", "PointerType");
            assert.StrictEqual(related, other, "RelatedTarget");
        }

        [Test]
        public static void FocusEventCarriesRelatedTarget(Assert assert)
        {
            var doc = Window.Instance.Document;
            var element = doc.CreateElement("input");
            var previous = doc.CreateElement("button");
            Element related = null;
            Action<Element, ElementEvent> onFocus = (e, evt) => { related = evt.RelatedTarget; };
            element.Bind("focus", onFocus);

            element.DispatchEvent(new FocusEvent("focus", new FocusEventInit { RelatedTarget = previous }));
            assert.StrictEqual(related, previous, "RelatedTarget");

            element.DispatchEvent(new FocusEvent("focus"));
            assert.StrictEqual(related, null, "RelatedTarget is null when none was given");
        }

        [Test]
        public static void InputAndCompositionEventsCarryData(Assert assert)
        {
            var element = Window.Instance.Document.CreateElement("div");
            string seen = "";
            Action<Element, ElementEvent> onInput = (e, evt) =>
            {
                var input = (InputEvent)evt;
                seen += input.InputType + ":" + input.Data + ":" + evt.IsComposing + ";";
            };
            Action<Element, ElementEvent> onCompose = (e, evt) => { seen += "compose:" + ((CompositionEvent)evt).Data + ";"; };
            element.Bind("beforeinput", onInput);
            element.Bind("compositionupdate", onCompose);

            element.DispatchEvent(new InputEvent("beforeinput", new InputEventInit { InputType = "insertText", Data = "x", IsComposing = true }));
            element.DispatchEvent(new CompositionEvent("compositionupdate", new CompositionEventInit { Data = "ka" }));

            assert.StrictEqual(seen, "insertText:x:true;compose:ka;", "InputType, Data, IsComposing and composition Data");
        }

        [Test]
        public static void ClipboardEventCarriesClipboardData(Assert assert)
        {
            var element = Window.Instance.Document.CreateElement("div");
            var data = new DataTransfer();
            data.SetData("text/plain", "pasted");
            string text = null;
            Action<Element, ElementEvent> onPaste = (e, evt) =>
            {
                text = ((ClipboardEvent)evt).ClipboardData.GetData("text/plain");
            };
            element.Bind("paste", onPaste);

            element.DispatchEvent(new ClipboardEvent("paste", new ClipboardEventInit { ClipboardData = data }));
            assert.StrictEqual(text, "pasted", "the handler reads the init's data");
            assert.StrictEqual(new ClipboardEvent("copy").ClipboardData, null, "no data without an init");
        }

        [Test]
        public static void DocumentDispatchesConstructedEvent(Assert assert)
        {
            var doc = Window.Instance.Document;
            int calls = 0;
            Action<ElementEvent> listener = evt => { calls++; };
            doc.AddEventListener("event-ctor-ping", listener);

            bool notCanceled = doc.DispatchEvent(new Event("event-ctor-ping"));
            doc.RemoveEventListener("event-ctor-ping", listener);
            assert.StrictEqual(notCanceled, true, "not canceled");
            assert.StrictEqual(calls, 1, "the document's listener ran");
        }

        private static string ModifiersSeen(KeyboardEventInit init)
        {
            var element = Window.Instance.Document.CreateElement("div");
            string seen = null;
            Action<Element, ElementEvent> handler = (e, evt) =>
            {
                seen = "ctrl=" + evt.CtrlKey + " shift=" + evt.ShiftKey + " alt=" + evt.AltKey;
            };
            element.Bind("keydown", handler);
            element.DispatchEvent(new KeyboardEvent("keydown", init));
            return seen;
        }

        [System.Runtime.CompilerServices.Script("return o instanceof window[name];")]
        private static extern bool IsInstance(object o, string name);
    }
}
