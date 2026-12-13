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
    /// In the browser it is a DocumentFragment. Here it derives from <see cref="Node"/>, so
    /// <see cref="Node.FirstChild"/> and <see cref="Node.LastChild"/> are typed as the text,
    /// comment or element nodes they can be. It has no getElementsByTagName; use
    /// <see cref="GetElementById(string)"/>.
    /// </summary>
    [IgnoreNamespace]
    public sealed class ShadowRoot : Node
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

        /// <summary>
        /// Adds <paramref name="child"/> as the last child of the shadow tree.
        /// </summary>
        /// <returns> The added node. </returns>
        public extern Node AppendChild(Node child);

        /// <summary>
        /// Finds the element in the shadow tree with the given id; null when there is none.
        /// </summary>
        public extern Element GetElementById(string id);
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
