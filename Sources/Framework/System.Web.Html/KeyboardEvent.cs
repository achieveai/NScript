//-----------------------------------------------------------------------
// <copyright file="KeyboardEvent.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace System.Web.Html
{
    using System.Runtime.CompilerServices;

    /// <summary>
    /// A key event. Build one to dispatch; a handler bound to a key event gets an
    /// <see cref="ElementEvent"/>, which already has the key members.
    /// </summary>
    [IgnoreNamespace]
    public sealed class KeyboardEvent : ElementEvent
    {
        public extern KeyboardEvent(string type);

        public extern KeyboardEvent(string type, KeyboardEventInit init);

        /// <summary>
        /// Where the key is: 0 standard, 1 left, 2 right, 3 numpad.
        /// </summary>
        public extern int Location
        { get; }
    }

    /// <summary>
    /// Options for <see cref="KeyboardEvent"/>.
    /// </summary>
    [JsonType]
    public class KeyboardEventInit : EventModifierInit
    {
        public extern string Key
        { get; set; }

        public extern string Code
        { get; set; }

        public extern int Location
        { get; set; }

        public extern bool Repeat
        { get; set; }

        public extern bool IsComposing
        { get; set; }
    }
}
