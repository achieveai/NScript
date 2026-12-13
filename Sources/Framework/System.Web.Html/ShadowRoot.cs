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
    /// In the browser it is a DocumentFragment. This facade stands alone and declares only
    /// members a native ShadowRoot has; it inherits neither <see cref="Node"/> nor
    /// <see cref="DocumentFragment"/>, whose facades include element-only members.
    /// </summary>
    [IgnoreNamespace]
    public sealed class ShadowRoot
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
        /// Gets the first child: a text, comment or element node; null when the tree is empty.
        /// </summary>
        public extern Node FirstChild
        { get; }

        /// <summary>
        /// Gets the last child: a text, comment or element node; null when the tree is empty.
        /// </summary>
        public extern Node LastChild
        { get; }

        /// <summary>
        /// Adds <paramref name="child"/> as the last child of the shadow tree.
        /// </summary>
        /// <returns> The added node. </returns>
        public extern Node AppendChild(Node child);

        /// <summary>
        /// Inserts <paramref name="newChild"/> before <paramref name="referenceChild"/>, a child
        /// of the root; a null <paramref name="referenceChild"/> adds it at the end.
        /// </summary>
        /// <returns> The inserted node. </returns>
        public extern Node InsertBefore(Node newChild, Node referenceChild);

        /// <summary>
        /// Finds the element in the shadow tree with the given id; null when there is none.
        /// </summary>
        public extern Element GetElementById(string id);

        /// <summary>
        /// Finds the first element in the shadow tree that matches the CSS selector; null when
        /// none does.
        /// </summary>
        public extern Element QuerySelector(string selector);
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
