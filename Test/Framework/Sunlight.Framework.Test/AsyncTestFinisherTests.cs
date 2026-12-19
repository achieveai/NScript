//-----------------------------------------------------------------------
// <copyright file="AsyncTestFinisherTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Sunlight.Framework.Test
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;
    using System.Web;
    using System.Web.Html;
    using SunlightUnit;

    /// <summary>
    /// Checks <see cref="AsyncTestFinisher"/> two ways: with recorders in place of QUnit and the
    /// timer, and through the real <see cref="AsyncTestFinisher.Start"/> in QUnit.
    /// </summary>
    [TestFixture]
    public class AsyncTestFinisherTests
    {
        private const string ThrowingTestName = "A Guard throw fails only its own test";
        private const string ThrowingTestWait = "the deliberate Guard throw";
        private const int ThrowingTestWatchdogMs = 50;
        private const int ContinuationWaitMs = 100;

        private static readonly List<string> throwingTestFailures = new List<string>();
        private static Element throwingTestFixture;
        private static bool throwingTestStarted;

        // Static constructor because SunlightUnit has no todo attribute ([Test] emits only QUnit.test); TestSetup's docs register from here.
        static AsyncTestFinisherTests()
        {
            TestSetup.Log(details =>
            {
                if ((string)details["name"] == ThrowingTestName && !(bool)details["result"])
                {
                    throwingTestFailures.Add((string)details["message"]);
                }
            });
            TestSetup.Module("Sunlight.Framework.Test.AsyncTestFinisherTests (real QUnit)", new TestEnvironment());
            TestSetup.Todo(ThrowingTestName, AsyncTestFinisherTests.ThrowInsideGuard);
            TestSetup.Test("After a Guard throw the fixture is gone and nothing fails later", AsyncTestFinisherTests.ContinueAfterGuardThrow);
        }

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

            var thrown = new Exception("boom in guard");
            finisher.Guard(() => { throw thrown; });
            bool lateBodyRan = false;
            finisher.Guard(() => lateBodyRan = true);
            watchdog();

            assert.StrictEqual(log.Count, 4, "one failure, two cleanups, one release");
            string failure = log[0];
            assert.StrictEqual(failure.IndexOf("fail: the fake callback: a callback threw: "), 0, "the failure comes first and names the wait: " + failure);
            assert.IsTrue(failure.IndexOf("boom in guard") >= 0, "the failure carries the message: " + failure);
            string stack = thrown.Stack;
            if (stack != null && stack.Length > 0)
            {
                assert.IsTrue(failure.IndexOf(stack) >= 0, "the failure carries the stack: " + failure);
            }

            assert.StrictEqual(log[1], "cleanup 1", "the first cleanup runs after the failure");
            assert.StrictEqual(log[2], "cleanup 2", "the second cleanup runs next");
            assert.StrictEqual(log[3], "done", "the hold is released last");
            assert.IsFalse(lateBodyRan, "Guard does not run a body after the test ended");
        }

        // A stack without the message (Firefox, Safari) gets the message in front of it; a
        // stack that has it (V8) is used as is.
        [Test]
        public static void GuardThrowKeepsMessageAndStack(Assert assert)
        {
            var failures = new List<string>();
            var finisher = AsyncTestFinisher.Create(
                "the fake callback",
                message => failures.Add(message),
                () => { },
                scheduled => { });

            var thrown = new Exception("distinct message");
            AsyncTestFinisherTests.SetStack(thrown, "at controlledFrame (fake.js:1:1)");
            finisher.Guard(() => { throw thrown; });

            assert.StrictEqual(failures.Count, 1, "one failure");
            string failure = failures.Count > 0 ? failures[0] : string.Empty;
            assert.IsTrue(failure.IndexOf("distinct message") >= 0, "the failure carries the message: " + failure);
            assert.IsTrue(failure.IndexOf("at controlledFrame (fake.js:1:1)") >= 0, "the failure carries the stack unchanged: " + failure);
        }

        // QUnit.todo: passes only because the Guard throw records a failed assertion.
        private static void ThrowInsideGuard(Assert assert)
        {
            AsyncTestFinisherTests.throwingTestStarted = true;
            var finisher = AsyncTestFinisher.Start(assert, ThrowingTestWait, ThrowingTestWatchdogMs);
            var doc = Window.Instance.Document;
            var fixture = doc.CreateElement("div");
            doc.Body.AppendChild(fixture);
            AsyncTestFinisherTests.throwingTestFixture = fixture;
            finisher.OnCleanup(() => fixture.Remove());
            finisher.Guard(() => { throw new Exception("deliberate throw inside Guard"); });
        }

        // Runs right after the todo test and outlives its watchdog: it starts after the todo
        // test's Start and waits longer than the watchdog. A late assertion on the todo test, or
        // an uncaught error, would land here as a failure.
        private static void ContinueAfterGuardThrow(Assert assert)
        {
            var done = assert.Async(1);
            var fixture = AsyncTestFinisherTests.throwingTestFixture;

            // QUnit's Rerun link runs one test alone, so the todo partner never ran (#277). Only
            // a todo that never started is skipped: one that failed in setup still fails here.
            if (!AsyncTestFinisherTests.throwingTestStarted && AsyncTestFinisherTests.QUnitRunsASubset())
            {
                assert.IsTrue(true, "skipped: the todo test this one checks did not run in this filtered run");
                done();
                return;
            }

            assert.IsTrue(fixture != null, "the todo test attached its fixture");
            assert.IsFalse(fixture != null && fixture.IsConnected, "the fixture was removed before this test started");
            Globals.SetTimeout(
                () =>
                {
                    var failures = AsyncTestFinisherTests.throwingTestFailures;
                    assert.StrictEqual(failures.Count, 1, "the todo test recorded exactly one failure");
                    string failure = failures.Count > 0 ? failures[0] : string.Empty;
                    assert.StrictEqual(failure.IndexOf(ThrowingTestWait + ": a callback threw: "), 0, "the failure is the finisher's: " + failure);
                    assert.IsTrue(failure.IndexOf("deliberate throw inside Guard") >= 0, "the failure names the throw: " + failure);
                    done();
                },
                ContinuationWaitMs);
        }

        /// <summary>
        /// True when QUnit runs only some tests: a Rerun link (testId), a filter or a module.
        /// </summary>
        [Script(@"ex.stack = stack;")]
        private static extern void SetStack(Exception ex, string stack);

        [Script(@"var c = @:QUnit.config; return !!((c.testId && c.testId.length) || c.filter || c.module);")]
        private static extern bool QUnitRunsASubset();
    }
}
