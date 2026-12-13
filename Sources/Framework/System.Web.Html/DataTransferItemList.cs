//-----------------------------------------------------------------------
// <copyright file="DataTransferItemList.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace System.Web.Html
{
    using System.Runtime.CompilerServices;

    /// <summary>
    /// The items of a <see cref="DataTransfer"/>. Not an array: index it and read
    /// <see cref="Length"/>, or add and remove items.
    /// </summary>
    [IgnoreNamespace]
    public sealed class DataTransferItemList
    {
        private extern DataTransferItemList();

        /// <summary>
        /// Gets the number of items.
        /// </summary>
        public extern int Length
        { get; }

        /// <summary>
        /// Gets the item at <paramref name="index"/>.
        /// </summary>
        [IntrinsicProperty]
        public extern DataTransferItem this[int index]
        { get; }

        /// <summary>
        /// Adds a file. Returns the new item.
        /// </summary>
        public extern DataTransferItem Add(File file);

        /// <summary>
        /// Adds a string of a MIME type, such as "text/plain". Returns the new item; throws
        /// when an item of that type is already there.
        /// </summary>
        public extern DataTransferItem Add(string data, string type);

        /// <summary>
        /// Removes the item at <paramref name="index"/>.
        /// </summary>
        public extern void Remove(int index);

        /// <summary>
        /// Removes every item.
        /// </summary>
        public extern void Clear();
    }
}
