//-----------------------------------------------------------------------
// <copyright file="File.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace System.Web.Html
{
    using System;
    using System.Runtime.CompilerServices;

    /// <summary>
    /// Definition for File.
    /// </summary>
    [IgnoreNamespace, ScriptName("File")]
    public class File : Blob
    {
        /// <summary>
        /// Gets the file.
        /// </summary>
        /// <returns>
        /// .
        /// </returns>
        internal extern File();

        /// <summary>
        /// Creates a file from parts (strings, blobs or buffers), as the browser's
        /// <c>new File(parts, name)</c> does.
        /// </summary>
        /// <param name="parts"> The parts, such as <c>NativeArray.GetNativeArray(new string[] { text })</c>. </param>
        /// <param name="name"> The file name. </param>
        public extern File(NativeArray parts, string name);

        /// <summary>
        /// Creates a file from parts with a MIME type and a last-modified time.
        /// </summary>
        /// <param name="parts"> The parts, such as <c>NativeArray.GetNativeArray(new string[] { text })</c>. </param>
        /// <param name="name"> The file name. </param>
        /// <param name="options"> The type and last-modified time. </param>
        public extern File(NativeArray parts, string name, FilePropertyBag options);

        /// <summary>
        /// Gets the last-modified time in milliseconds since the Unix epoch.
        /// </summary>
        public extern double LastModified
        { get; }

        /// <summary>
        /// Gets the date of the last modified.
        /// </summary>
        /// <value>
        /// The date of the last modified.
        /// </value>
        public extern DateTime LastModifiedDate
        { get; }

        /// <summary>
        /// Gets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public extern string Name
        { get; }
    }

    /// <summary>
    /// Options for <see cref="File(NativeArray, string, FilePropertyBag)"/>.
    /// Emitted as a plain object literal: <c>{ type: ..., lastModified: ... }</c>.
    /// </summary>
    [JsonType]
    public sealed class FilePropertyBag : BlobCreateOptions
    {
        /// <summary>
        /// Gets or sets the last-modified time in milliseconds since the Unix epoch.
        /// </summary>
        public extern double LastModified
        { get; set; }
    }
}
