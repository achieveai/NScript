//-----------------------------------------------------------------------
// <copyright file="AsyncTestFinisherTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Sunlight.Framework.Test
{
    using System;
    using System.Collections.Generic;
    using SunlightUnit;

    /// <summary>
    /// Drives <see cref="AsyncTestFinisher"/> with recorders in place of QUnit and the timer,
    /// so a failing path is checked without making a real test fail.
    /// </summary>
    [TestFixture]
    public class AsyncTestFinisherTests
    {
        // A throw inside Guard ends the test once: one failure that carries the throw site,
        // then every cleanup, then one release. Later callbacks and the watchdog do nothing.
        [Test]
        public static void GuardThrowFailsOnceCleansUpThenReleases(Assert assert)
        {
            var log = new List<string>();
            Action watchdog = null;
            var finisher = AsyncTestFinisher.Create(
                "the fake callback",
                message => log.Add("fail: " + message),
                () => log.Add("done"),
                scheduled => watchdog = scheduled);
            finisher.OnCleanup(() => log.Add("cleanup 1"));
            finisher.OnCleanup(() => log.Add("cleanup 2"));

            finisher.Guard(() => { throw new Exception("boom in guard"); });
            bool lateBodyRan = false;
            finisher.Guard(() => lateBodyRan = true);
            watchdog();

            assert.StrictEqual(log.Count, 4, "one failure, two cleanups, one release");
            string failure = log[0];
            assert.StrictEqual(failure.IndexOf("fail: the fake callback: a callback threw: "), 0, "the failure comes first and names the wait: " + failure);
            assert.IsTrue(failure.IndexOf("boom in guard") >= 0, "the failure carries the message: " + failure);
            assert.IsTrue(failure.IndexOf("\n    at ") >= 0, "the failure carries the stack: " + failure);
            assert.StrictEqual(log[1], "cleanup 1", "the first cleanup runs after the failure");
            assert.StrictEqual(log[2], "cleanup 2", "the second cleanup runs next");
            assert.StrictEqual(log[3], "done", "the hold is released last");
            assert.IsFalse(lateBodyRan, "Guard does not run a body after the test ended");
        }
    }
}
