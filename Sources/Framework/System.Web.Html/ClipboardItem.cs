//-----------------------------------------------------------------------
// <copyright file="ClipboardItem.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace System.Web.Html
{
    using System.Runtime.CompilerServices;
    using System.Threading;

    /// <summary>
    /// One item read by <see cref="Clipboard.Read"/>: the same content in one or more MIME types.
    /// </summary>
    [IgnoreNamespace]
    public sealed class ClipboardItem
    {
        private extern ClipboardItem();

        /// <summary>
        /// The MIME types the item holds, such as "text/plain" and "text/html".
        /// </summary>
        public extern NativeArray<string> Types
        { get; }

        /// <summary>
        /// Gets the item's data for one of <see cref="Types"/>; the task rejects for any other type.
        /// </summary>
        public extern Task<Blob> GetType(string type);
    }
}
