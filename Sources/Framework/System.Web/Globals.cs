//-----------------------------------------------------------------------
// <copyright file="Globals.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace System.Web
{
    using System;
    using System.Runtime.CompilerServices;

    /// <summary>
    /// Definition for Globals
    /// </summary>
    [Extended, IgnoreNamespace, GlobalMethods]
    public static class Globals
    {
        /// <summary>
        /// Encode URI component.
        /// Normally called for Query Parameter Name or Value.
        /// </summary>
        /// <param name="str"> The. </param>
        /// <returns>
        /// Encoded URI components.
        /// Will Encode "@#$&=:/,;?+"
        /// Will NOT encode "~!*()"
        /// </returns>
        [ScriptAlias("encodeURIComponent")]
        public extern static string EncodeURIComponent(string str);

        /// <summary>
        /// Decode URI component.
        /// Normally called for Query Parameter Name or Value.
        /// </summary>
        /// <param name="str"> The. </param>
        /// <returns>
        /// Will Decode "@#$&=:/,;?+"
        /// Will NOT Decode "~!*()"
        /// </returns>
        [ScriptAlias("decodeURIComponent")]
        public extern static string DecodeURIComponent(string str);

        /// <summary>
        /// Encode URI.
        /// Normall called for whole URL.
        /// </summary>
        /// <param name="str"> The. </param>
        /// <returns>
        /// Will Encode: All special characters except below
        /// Will NOT encode "~!@#$&*()=:/,;?+'"
        /// </returns>
        [ScriptAlias("encodeURI")]
        public extern static string EncodeURI(string str);

        /// <summary>
        /// Decode URI.
        /// Normall called for whole URL.
        /// </summary>
        /// <param name="str"> The. </param>
        /// <returns>
        /// Will Decode: All special characters except below
        /// Will NOT decode "~!@#$&*()=:/,;?+'"
        /// </returns>
        [ScriptAlias("decodeURI")]
        public extern static string DecodeURI(string str);

        [ScriptAlias("clearImmediate")]
        public extern static void ClearImmediate(int timeoutHandle);

        [ScriptAlias("clearTimeout")]
        public extern static void ClearTimeout(int timeoutHandle);

        [ScriptAlias("setImmediate")]
        public extern static void SetImmediate(Action callback);

        [ScriptAlias("queueMicrotask")]
        public extern static void QueueMicrotask(Action callback);

        [ScriptAlias("setTimeout")]
        public extern static int SetTimeout(Action callback, int interval);

        [ScriptAlias("clearInterval")]
        public extern static void ClearInterval(int timeoutHandle);

        [ScriptAlias("setInterval")]
        public extern static int SetInterval(Action callback, int interval);

        [ScriptAlias("requestAnimationFrame")]
        public extern static int RequestAnimationFrame(Action callback);

        /// <summary>
        /// Runs <paramref name="callback"/> when the browser is idle. Calls the global
        /// <c>requestIdleCallback</c> directly; Safari does not have it, so there this throws
        /// a ReferenceError.
        /// </summary>
        /// <returns> The handle for <see cref="CancelIdleCallback(int)"/>. </returns>
        [ScriptAlias("requestIdleCallback")]
        public extern static int RequestIdleCallback(Action<IdleDeadline> callback);

        /// <summary>
        /// Runs <paramref name="callback"/> when the browser is idle. Once
        /// <see cref="IdleRequestOptions.Timeout"/> milliseconds pass, the callback is queued even
        /// if the browser is not idle; it then runs when the event loop reaches it, with
        /// <see cref="IdleDeadline.DidTimeout"/> true. The timeout does not promise a start time.
        /// Safari does not have <c>requestIdleCallback</c>, so there this throws a ReferenceError.
        /// </summary>
        /// <returns> The handle for <see cref="CancelIdleCallback(int)"/>. </returns>
        [ScriptAlias("requestIdleCallback")]
        public extern static int RequestIdleCallback(Action<IdleDeadline> callback, IdleRequestOptions options);

        [ScriptAlias("cancelIdleCallback")]
        public extern static void CancelIdleCallback(int handle);
    }
}
