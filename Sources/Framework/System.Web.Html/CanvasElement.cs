//-----------------------------------------------------------------------
// <copyright file="CanvasElement.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace System.Web.Html
{
    using System.Runtime.CompilerServices;
    using System.Web.Html.Graphics;

    /// <summary>
    /// Definition for CanvasElement.
    /// </summary>
    [IgnoreNamespace, ScriptName("HTMLCanvasElement")]
    public sealed class CanvasElement : Element
    {
        /// <summary>
        /// Gets the canvas element.
        /// </summary>
        /// <returns>
        /// .
        /// </returns>
        private extern CanvasElement();

        /// <summary>
        /// Gets or sets the height.
        /// </summary>
        /// <value>
        /// The height.
        /// </value>
        public extern int Height
        { get; set; }

        /// <summary>
        /// Gets or sets the width.
        /// </summary>
        /// <value>
        /// The width.
        /// </value>
        public extern int Width
        { get; set; }

        /// <summary>
        /// Gets a context.
        /// </summary>
        /// <param name="contextID"> Identifier for the context. </param>
        /// <returns>
        /// The context.
        /// </returns>
        public extern CanvasContext GetContext(string contextID);

        /// <summary>
        /// Gets a context.
        /// </summary>
        /// <param name="renderingType"> Type of the rendering. </param>
        /// <returns>
        /// The context.
        /// </returns>
        public extern CanvasContext GetContext(Rendering renderingType);

        /// <summary>
        /// Gets the data url.
        /// </summary>
        /// <returns>
        /// The data url.
        /// </returns>
        [ScriptName("toDataURL")]
        public extern string GetDataUrl();

        /// <summary>
        /// Gets a data url.
        /// </summary>
        /// <param name="type"> The type. </param>
        /// <returns>
        /// The data url.
        /// </returns>
        [ScriptName("toDataURL")]
        public extern string GetDataUrl(string type);

        /// <summary>
        /// Gets a data url.
        /// </summary>
        /// <param name="type">    The type. </param>
        /// <param name="quality"> The image quality, from 0 to 1, for lossy types such as image/jpeg. </param>
        /// <returns>
        /// The data url.
        /// </returns>
        [ScriptName("toDataURL")]
        public extern string GetDataUrl(string type, double quality);

        /// <summary>
        /// Gets a data url.
        /// </summary>
        /// <param name="type">          The type. </param>
        /// <param name="typeArguments"> A variable-length parameters list containing type arguments. </param>
        /// <returns>
        /// The data url.
        /// </returns>
        public string GetDataUrl(string type, params object[] typeArguments)
        {
            // toDataURL's only option is a quality number. Passed as object it is a boxed
            // value, which the browser ignores, so unbox it for the typed overload (#261).
            if (typeArguments != null && typeArguments.Length > 0)
            {
                object quality = typeArguments[0];
                if (quality is double d) { return this.GetDataUrl(type, d); }
                if (quality is float f) { return this.GetDataUrl(type, f); }
                if (quality is int i) { return this.GetDataUrl(type, i); }
            }

            return this.GetDataUrl(type);
        }

        /// <summary>
        /// Encodes the canvas as a PNG <see cref="Blob"/>.
        /// </summary>
        /// <param name="callback">
        /// Called with the blob, or with null when no blob can be made, for example when the
        /// canvas has zero width or height.
        /// </param>
        public extern void ToBlob(Action<Blob> callback);

        /// <summary>
        /// Encodes the canvas as a <see cref="Blob"/> of the requested type. The type is a
        /// request: a type the browser cannot encode gives a PNG; check <see cref="Blob.Type"/>.
        /// </summary>
        /// <param name="callback">
        /// Called with the blob, or with null when no blob can be made, for example when the
        /// canvas has zero width or height.
        /// </param>
        /// <param name="type"> The image MIME type, such as "image/jpeg". </param>
        public extern void ToBlob(Action<Blob> callback, string type);
    }
}