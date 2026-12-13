//-----------------------------------------------------------------------
// <copyright file="ShadowRoot.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace System.Web.Html
{
    using System.Runtime.CompilerServices;

    /// <summary>
    /// The root of an element's shadow tree, from <see cref="Element.AttachShadow(ShadowRootInit)"/>.
    /// </summary>
    [IgnoreNamespace]
    public sealed class ShadowRoot : DocumentFragment
    {
        private extern ShadowRoot();

        /// <summary>
        /// Gets the element the shadow root is attached to.
        /// </summary>
        public extern Element Host
        { get; }

        /// <summary>
        /// Gets the mode. One of the <see cref="ShadowRootMode"/> values.
        /// </summary>
        public extern string Mode
        { get; }

        /// <summary>
        /// Gets or sets the markup of the shadow tree.
        /// </summary>
        public extern string InnerHTML
        { get; set; }
    }

    /// <summary>
    /// Options for <see cref="Element.AttachShadow(ShadowRootInit)"/>.
    /// Emitted as a plain object literal: <c>{ mode: ... }</c>.
    /// </summary>
    [JsonType]
    public sealed class ShadowRootInit
    {
        /// <summary>
        /// Gets or sets the mode. One of the <see cref="ShadowRootMode"/> values.
        /// </summary>
        public extern string Mode
        { get; set; }
    }

    /// <summary>
    /// Values for <see cref="ShadowRootInit.Mode"/>.
    /// </summary>
    public static class ShadowRootMode
    {
        public const string Open = "open";
        public const string Closed = "closed";
    }
}
