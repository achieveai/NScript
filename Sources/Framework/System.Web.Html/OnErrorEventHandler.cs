//-----------------------------------------------------------------------
// <copyright file="OnErrorEventHandler.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace System.Web.Html
{
    /// <summary>
    /// The shape of <see cref="Window.OnErrorHandler"/> (<c>window.onerror</c>).
    /// Return true to stop the browser reporting the error.
    /// </summary>
    /// <param name="message"> The error message. </param>
    /// <param name="source"> The script URL. </param>
    /// <param name="line"> The line number. </param>
    /// <param name="column"> The column number. </param>
    /// <param name="error"> The thrown value. </param>
    public delegate bool OnErrorEventHandler(string message, string source, int line, int column, object error);
}
