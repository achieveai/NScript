//-----------------------------------------------------------------------
// <copyright file="FocusOptions.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace System.Web.Html
{
    using System.Runtime.CompilerServices;

    /// <summary>
    /// Options for <see cref="Element.Focus(FocusOptions)"/>. Emitted as a plain object literal:
    /// <c>{ preventScroll: true }</c>.
    /// </summary>
    [JsonType]
    public sealed class FocusOptions
    {
        /// <summary>
        /// When true, the browser does not scroll the element into view.
        /// </summary>
        public extern bool PreventScroll
        { get; set; }
    }
}
