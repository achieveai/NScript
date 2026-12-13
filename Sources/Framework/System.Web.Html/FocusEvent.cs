//-----------------------------------------------------------------------
// <copyright file="FocusEvent.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace System.Web.Html
{
    using System.Runtime.CompilerServices;

    /// <summary>
    /// A focus or blur event. Build one to dispatch; a handler bound to focus or blur gets an
    /// <see cref="ElementEvent"/>, which has <see cref="ElementEvent.RelatedTarget"/>.
    /// </summary>
    [IgnoreNamespace]
    public sealed class FocusEvent : ElementEvent
    {
        public extern FocusEvent(string type);

        public extern FocusEvent(string type, FocusEventInit init);
    }

    /// <summary>
    /// Options for <see cref="FocusEvent"/>.
    /// </summary>
    [JsonType]
    public class FocusEventInit : EventInit
    {
        public extern Element RelatedTarget
        { get; set; }
    }
}
