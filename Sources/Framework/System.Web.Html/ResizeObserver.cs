//-----------------------------------------------------------------------
// <copyright file="ResizeObserver.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace System.Web.Html
{
    using System.Runtime.CompilerServices;

    /// <summary>
    /// The browser's ResizeObserver. The callback gets the changed entries and the observer.
    /// Sizes arrive only through the callback, after layout, so reading them forces no layout.
    /// </summary>
    [IgnoreNamespace]
    public sealed class ResizeObserver
    {
        /// <summary>
        /// Creates an observer that calls <paramref name="callback"/> when an observed element's size changes.
        /// </summary>
        /// <param name="callback"> Called with the changed entries and this observer. </param>
        public extern ResizeObserver(Action<NativeArray<ResizeObserverEntry>, ResizeObserver> callback);

        /// <summary>
        /// Starts observing the element's content box.
        /// </summary>
        public extern void Observe(Element target);

        /// <summary>
        /// Starts observing the element with the given options.
        /// </summary>
        public extern void Observe(Element target, ResizeObserverOptions options);

        /// <summary>
        /// Stops observing the element.
        /// </summary>
        public extern void Unobserve(Element target);

        /// <summary>
        /// Stops observing every element.
        /// </summary>
        public extern void Disconnect();
    }

    /// <summary>
    /// One element's size change, handed to the <see cref="ResizeObserver"/> callback.
    /// </summary>
    [IgnoreNamespace]
    public sealed class ResizeObserverEntry
    {
        private extern ResizeObserverEntry();

        /// <summary>
        /// Gets the observed element.
        /// </summary>
        public extern Element Target
        { get; }

        /// <summary>
        /// Gets the element's content rectangle.
        /// </summary>
        public extern ClientRect ContentRect
        { get; }
    }

    /// <summary>
    /// Options for <see cref="ResizeObserver.Observe(Element, ResizeObserverOptions)"/>.
    /// Emitted as a plain object literal: <c>{ box: ... }</c>.
    /// </summary>
    [JsonType]
    public sealed class ResizeObserverOptions
    {
        /// <summary>
        /// Gets or sets the box to observe. One of the <see cref="ResizeObserverBoxOptions"/> values.
        /// </summary>
        public extern string Box
        { get; set; }
    }

    /// <summary>
    /// Values for <see cref="ResizeObserverOptions.Box"/>.
    /// </summary>
    public static class ResizeObserverBoxOptions
    {
        public const string ContentBox = "content-box";
        public const string BorderBox = "border-box";
        public const string DevicePixelContentBox = "device-pixel-content-box";
    }
}
