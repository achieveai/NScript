//-----------------------------------------------------------------------
// <copyright file="DataTransfer.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace System.Web.Html
{
    using System.Runtime.CompilerServices;

    /// <summary>
    /// Definition of DataTransfer
    /// </summary>
    [IgnoreNamespace]
    public sealed class DataTransfer
    {
        public extern DataTransfer();

        public extern DropEffect DropEffect
        { get; set; }

        public extern DropEffects EffectAllowed
        { get; set; }

        public extern void ClearData();

        public void ClearData(DataFormat format)
        {
            this.ClearData(
                format == DataFormat.Text
                    ? DataFormatStrings.Text
                    : DataFormatStrings.URL);
        }

        public string GetData(DataFormat format)
        {
            return this.GetData(
                format == DataFormat.Text
                    ? DataFormatStrings.Text
                    : DataFormatStrings.URL);
        }

        public bool SetData(DataFormat format, string data)
        {
            return this.SetData(
                format == DataFormat.Text
                    ? DataFormatStrings.Text
                    : DataFormatStrings.URL,
                data);
        }

        /// <summary>
        /// Gets the items being dragged (files and strings). Not an array: loop with
        /// <c>Length</c> and the indexer. Typed <c>NativeArray&lt;DataTransferItem&gt;</c>
        /// before 1.1.30; see "Breaking changes in 1.1.30" in docs/framework/web.md.
        /// </summary>
        public extern DataTransferItemList Items
        { get; }

        /// <summary>
        /// Removes the data for a MIME type, such as "text/plain".
        /// </summary>
        public extern void ClearData(string format);

        /// <summary>
        /// Gets the data for a MIME type, such as "text/plain". Empty when there is none.
        /// </summary>
        public extern string GetData(string format);

        /// <summary>
        /// Sets the data for a MIME type, such as "text/plain".
        /// The browser returns nothing; the bool result is always falsy.
        /// </summary>
        public extern bool SetData(string format, string data);
    }
}