//-----------------------------------------------------------------------
// <copyright file="CompositionEvent.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace System.Web.Html
{
    using System.Runtime.CompilerServices;

    /// <summary>
    /// The event of an IME compositionstart, compositionupdate or compositionend. A handler bound
    /// to the event name gets an <see cref="ElementEvent"/>; cast it to read <see cref="Data"/>.
    /// </summary>
    [IgnoreNamespace]
    public sealed class CompositionEvent : ElementEvent
    {
        public extern CompositionEvent(string type);

        public extern CompositionEvent(string type, CompositionEventInit init);

        /// <summary>
        /// The text being composed.
        /// </summary>
        public extern string Data
        { get; }
    }

    /// <summary>
    /// Options for <see cref="CompositionEvent"/>.
    /// </summary>
    [JsonType]
    public class CompositionEventInit : EventInit
    {
        public extern string Data
        { get; set; }
    }
}
