//-----------------------------------------------------------------------
// <copyright file="AsyncTestFinisher.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Sunlight.Framework.Test
{
    using System;
    using System.Collections.Generic;
    using System.Web;
    using SunlightUnit;

    /// <summary>
    /// Ends an async browser test exactly once, on every path. One <c>finished</c> flag
    /// guards everything:
    /// - an error in a callback is recorded as a failed assertion before <c>done()</c>;
    /// - a callback or settlement that arrives after the test ended is ignored;
    /// - each fixture is registered with <see cref="OnCleanup"/> as soon as it is attached,
    ///   and every cleanup runs, even when another one or a later setup step throws;
    /// - a test that never ends fails with "... never came" when the watchdog fires (2 s by default).
    /// </summary>
    internal sealed class AsyncTestFinisher
    {
        private readonly string waitingFor;
        private readonly Action<string> recordFailure;
        private readonly Action done;
        private readonly List<Action> cleanups = new List<Action>();
        private bool finished;

        private AsyncTestFinisher(string waitingFor, Action<string> recordFailure, Action done)
        {
            this.waitingFor = waitingFor;
            this.recordFailure = recordFailure;
            this.done = done;
        }

        /// <summary>
        /// Takes QUnit's async hold and starts the watchdog. Call it before attaching fixtures.
        /// </summary>
        public static AsyncTestFinisher Start(Assert assert, string waitingFor, int watchdogMs = 2000)
        {
            return AsyncTestFinisher.Create(
                waitingFor,
                message => assert.IsTrue(false, message),
                assert.Async(1),
                watchdog => Globals.SetTimeout(watchdog, watchdogMs));
        }

        /// <summary>
        /// Builds a finisher from its three effects: record a failure, release the hold, and
        /// schedule the watchdog. <see cref="Start"/> wires them to QUnit and a timer;
        /// AsyncTestFinisherTests passes recorders.
        /// </summary>
        internal static AsyncTestFinisher Create(string waitingFor, Action<string> recordFailure, Action done, Action<Action> scheduleWatchdog)
        {
            var finisher = new AsyncTestFinisher(waitingFor, recordFailure, done);
            scheduleWatchdog(() => finisher.Fail(waitingFor + " never came"));
            return finisher;
        }

        /// <summary>
        /// Registers a cleanup to run when the test ends.
        /// </summary>
        public void OnCleanup(Action cleanup)
        {
            this.cleanups.Add(cleanup);
        }

        /// <summary>
        /// Runs <paramref name="body"/> unless the test has ended. If it throws, the test fails
        /// and ends.
        /// </summary>
        public void Guard(Action body)
        {
            if (this.finished)
            {
                return;
            }

            try
            {
                body();
            }
            catch (Exception ex)
            {
                this.Fail(this.waitingFor + ": a callback threw: " + AsyncTestFinisher.Describe(ex));
            }
        }

        /// <summary>
        /// Wraps a final callback, such as a promise settlement: it runs <paramref name="body"/>
        /// through <see cref="Guard"/>, then ends the test. Ignored once the test has ended.
        /// </summary>
        public Action<T> Settle<T>(Action<T> body)
        {
            return value =>
            {
                this.Guard(() => body(value));
                this.Finish();
            };
        }

        /// <summary>
        /// Records a failed assertion and ends the test. Ignored once the test has ended.
        /// </summary>
        public void Fail(string message)
        {
            if (this.finished)
            {
                return;
            }

            this.recordFailure(message);
            this.Finish();
        }

        /// <summary>
        /// Runs every cleanup, then releases QUnit's hold. Only the first call does anything.
        /// </summary>
        public void Finish()
        {
            if (this.finished)
            {
                return;
            }

            this.finished = true;
            try
            {
                for (int i = 0; i < this.cleanups.Count; i++)
                {
                    try
                    {
                        this.cleanups[i]();
                    }
                    catch (Exception ex)
                    {
                        this.recordFailure("cleanup after " + this.waitingFor + " threw: " + AsyncTestFinisher.Describe(ex));
                    }
                }
            }
            finally
            {
                this.done();
            }
        }

        // The stack keeps the original throw site (V8 starts it with the message); without
        // one, the message is all there is.
        private static string Describe(Exception ex)
        {
            // V8 starts the stack with "Error: <message>"; Firefox and Safari leave the message out.
            string stack = ex.Stack;
            if (stack == null || stack.Length == 0)
            {
                return ex.Message;
            }

            return ex.Message != null && ex.Message.Length > 0 && stack.IndexOf(ex.Message) < 0
                ? ex.Message + "\n" + stack
                : stack;
        }
    }
}
