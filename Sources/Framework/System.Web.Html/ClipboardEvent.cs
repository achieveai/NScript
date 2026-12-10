//-----------------------------------------------------------------------
// <copyright file="ClipboardEvent.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace System.Web.Html
{
    using System.Runtime.CompilerServices;

    /// <summary>
    /// The event of a paste, copy or cut. A handler bound to the event name gets an
    /// <see cref="ElementEvent"/>; cast it to read <see cref="ClipboardData"/>.
    /// </summary>
    [IgnoreNamespace, ScriptName("Object")]
    public sealed class ClipboardEvent : ElementEvent
    {
        private extern ClipboardEvent();

        /// <summary>
        /// The event's data; null on a synthetic event made without one.
        /// </summary>
        public extern DataTransfer ClipboardData
        { get; }
    }
}
