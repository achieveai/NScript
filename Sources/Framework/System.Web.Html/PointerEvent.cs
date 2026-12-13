//-----------------------------------------------------------------------
// <copyright file="PointerEvent.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace System.Web.Html
{
    using System.Runtime.CompilerServices;

    /// <summary>
    /// A pointer event. Build one to dispatch; a handler bound to a pointer event gets an
    /// <see cref="ElementEvent"/>, which has <see cref="ElementEvent.PointerId"/>.
    /// </summary>
    [IgnoreNamespace]
    public sealed class PointerEvent : MouseEvent
    {
        public extern PointerEvent(string type);

        public extern PointerEvent(string type, PointerEventInit init);

        /// <summary>
        /// "mouse", "pen" or "touch".
        /// </summary>
        public extern string PointerType
        { get; }

        public extern bool IsPrimary
        { get; }

        public extern double Width
        { get; }

        public extern double Height
        { get; }

        public extern double Pressure
        { get; }
    }

    /// <summary>
    /// Options for <see cref="PointerEvent"/>.
    /// </summary>
    [JsonType]
    public class PointerEventInit : MouseEventInit
    {
        public extern int PointerId
        { get; set; }

        public extern string PointerType
        { get; set; }

        public extern bool IsPrimary
        { get; set; }

        public extern double Width
        { get; set; }

        public extern double Height
        { get; set; }

        public extern double Pressure
        { get; set; }
    }
}
