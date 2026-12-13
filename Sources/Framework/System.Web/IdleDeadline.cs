//-----------------------------------------------------------------------
// <copyright file="IdleDeadline.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace System.Web
{
    using System.Runtime.CompilerServices;

    /// <summary>
    /// Handed to a <see cref="Globals.RequestIdleCallback(Action{IdleDeadline})"/> callback.
    /// </summary>
    [IgnoreNamespace]
    public sealed class IdleDeadline
    {
        private extern IdleDeadline();

        /// <summary>
        /// Gets a value indicating whether the callback runs because its timeout expired.
        /// </summary>
        public extern bool DidTimeout
        { get; }

        /// <summary>
        /// Gets the milliseconds left in the current idle period; 0 when it is over.
        /// </summary>
        public extern double TimeRemaining();
    }

    /// <summary>
    /// Options for <see cref="Globals.RequestIdleCallback(Action{IdleDeadline}, IdleRequestOptions)"/>.
    /// Emitted as a plain object literal: <c>{ timeout: ... }</c>.
    /// </summary>
    [JsonType]
    public sealed class IdleRequestOptions
    {
        /// <summary>
        /// Gets or sets the milliseconds after which the callback runs even if the browser is not idle.
        /// </summary>
        public extern int Timeout
        { get; set; }
    }
}
