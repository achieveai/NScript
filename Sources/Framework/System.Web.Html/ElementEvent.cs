//-----------------------------------------------------------------------
// <copyright file="ElementEvent.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace System.Web.Html
{
    using System.Runtime.CompilerServices;

    /// <summary>
    /// Definition for ElementEvent.
    /// </summary>
    [IgnoreNamespace, ScriptName("Object")]
    public class ElementEvent : Event
    {
        /// <summary>
        /// Gets a value indicating whether the alternate key.
        /// </summary>
        /// <value>
        /// true if alternate key, false if not.
        /// </value>
        public extern bool AltKey
        { get; }

        /// <summary>
        /// Gets the button.
        /// </summary>
        /// <value>
        /// The button.
        /// </value>
        public extern int Button
        { get; }

        /// <summary>
        /// Gets a value indicating whether the control key.
        /// </summary>
        /// <value>
        /// true if control key, false if not.
        /// </value>
        public extern bool CtrlKey
        { get; }

        /// <summary>
        /// Gets the data transfer.
        /// </summary>
        /// <value>
        /// The data transfer.
        /// </value>
        public extern DataTransfer DataTransfer
        { get; }

        /// <summary>
        /// Gets the detail.
        /// </summary>
        /// <value>
        /// The detail.
        /// </value>
        public extern string Detail
        { get; }

        /// <summary>
        /// Gets from element.
        /// </summary>
        /// <value>
        /// from element.
        /// </value>
        public extern Element FromElement
        { get; }

        /// <summary>
        /// Gets the key code.
        /// </summary>
        /// <value>
        /// The key code.
        /// </value>
        public extern int KeyCode
        { get; }

        /// <summary>
        /// Gets the key value of a keyboard event, such as "a", "Enter" or "ArrowUp".
        /// </summary>
        public extern string Key
        { get; }

        /// <summary>
        /// Gets the physical key code of a keyboard event, such as "KeyA" or "Enter".
        /// </summary>
        public extern string Code
        { get; }

        /// <summary>
        /// Gets a value indicating whether a keyboard event is an auto-repeat.
        /// </summary>
        public extern bool Repeat
        { get; }

        /// <summary>
        /// Gets a value indicating whether the meta key.
        /// </summary>
        /// <value>
        /// true if meta key, false if not.
        /// </value>
        public extern bool MetaKey
        { get; }

        /// <summary>
        /// Gets the offset x coordinate.
        /// </summary>
        /// <value>
        /// The offset x coordinate.
        /// </value>
        public extern int OffsetX
        { get; }

        /// <summary>
        /// Gets the offset y coordinate.
        /// </summary>
        /// <value>
        /// The offset y coordinate.
        /// </value>
        public extern int OffsetY
        { get; }

        /// <summary>
        /// Gets a value indicating whether the shift key.
        /// </summary>
        /// <value>
        /// true if shift key, false if not.
        /// </value>
        public extern bool ShiftKey
        { get; }

        /// <summary>
        /// Gets target for the.
        /// </summary>
        /// <value>
        /// The target.
        /// </value>
        public new extern Element Target
        { get; }

        /// <summary>
        /// Gets the Date/Time of the time stamp.
        /// </summary>
        /// <value>
        /// The time stamp.
        /// </value>
        public extern DateTime TimeStamp
        { get; }

        /// <summary>
        /// Gets to element.
        /// </summary>
        /// <value>
        /// to element.
        /// </value>
        public extern Element ToElement
        { get; }

        public extern Number ClientX
        { get; }

        public extern Number ClientY
        { get; }

        /// <summary>
        /// The pointer's id on a pointer event; undefined on other events.
        /// </summary>
        public extern int PointerId
        { get; }

        /// <summary>
        /// The other element of a focus, blur or mouse over/out event: the one losing or
        /// gaining focus, or the one the pointer left or entered. Every mouse, pointer and
        /// focus event has it, and it is null when there is none (as on a click). It is
        /// undefined only when the native event lacks the member, as on keydown, input or
        /// change; compare with null using <c>==</c>, which is true for both.
        /// </summary>
        public extern Element RelatedTarget
        { get; }

        /// <summary>
        /// True when a key or input event happens inside an IME composition. Only native
        /// KeyboardEvent and InputEvent objects have it; on other events it is undefined, not
        /// false, so <c>evt.IsComposing == false</c> is false there. Test
        /// <c>evt.IsComposing</c> or <c>!evt.IsComposing</c> instead.
        /// </summary>
        public extern bool IsComposing
        { get; }
    }

    /// <summary>
    /// Options shared by key and mouse event constructors: the modifier keys.
    /// </summary>
    [JsonType]
    public class EventModifierInit : EventInit
    {
        public extern bool CtrlKey
        { get; set; }

        public extern bool ShiftKey
        { get; set; }

        public extern bool AltKey
        { get; set; }

        public extern bool MetaKey
        { get; set; }
    }
}