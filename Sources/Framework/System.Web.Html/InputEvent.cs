//-----------------------------------------------------------------------
// <copyright file="InputEvent.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace System.Web.Html
{
    using System.Runtime.CompilerServices;

    /// <summary>
    /// The event of a beforeinput or input. A handler bound to the event name gets an
    /// <see cref="ElementEvent"/>; cast it to read <see cref="InputType"/> and <see cref="Data"/>.
    /// </summary>
    [IgnoreNamespace]
    public sealed class InputEvent : ElementEvent
    {
        public extern InputEvent(string type);

        public extern InputEvent(string type, InputEventInit init);

        /// <summary>
        /// The kind of edit, such as "insertText" or "deleteContentBackward".
        /// </summary>
        public extern string InputType
        { get; }

        /// <summary>
        /// The inserted text; null when the edit inserts none.
        /// </summary>
        public extern string Data
        { get; }
    }

    /// <summary>
    /// Options for <see cref="InputEvent"/>.
    /// </summary>
    [JsonType]
    public class InputEventInit : EventInit
    {
        public extern string InputType
        { get; set; }

        public extern string Data
        { get; set; }

        public extern bool IsComposing
        { get; set; }
    }
}
