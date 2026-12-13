//-----------------------------------------------------------------------
// <copyright file="MouseEvent.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace System.Web.Html
{
    using System.Runtime.CompilerServices;

    /// <summary>
    /// A mouse event. Build one to dispatch; a handler bound to a mouse event gets an
    /// <see cref="ElementEvent"/>, which already has the mouse members.
    /// </summary>
    [IgnoreNamespace]
    public class MouseEvent : ElementEvent
    {
        public extern MouseEvent(string type);

        public extern MouseEvent(string type, MouseEventInit init);

        /// <summary>
        /// The pressed buttons as bit flags: 1 primary, 2 secondary, 4 middle.
        /// </summary>
        public extern int Buttons
        { get; }

        public extern Number ScreenX
        { get; }

        public extern Number ScreenY
        { get; }
    }

    /// <summary>
    /// Options for <see cref="MouseEvent"/>.
    /// </summary>
    [JsonType]
    public class MouseEventInit : EventModifierInit
    {
        public extern double ScreenX
        { get; set; }

        public extern double ScreenY
        { get; set; }

        public extern double ClientX
        { get; set; }

        public extern double ClientY
        { get; set; }

        public extern int Button
        { get; set; }

        public extern int Buttons
        { get; set; }

        public extern Element RelatedTarget
        { get; set; }
    }
}
