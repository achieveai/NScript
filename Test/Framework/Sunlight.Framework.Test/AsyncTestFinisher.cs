//-----------------------------------------------------------------------
// <copyright file="AsyncTestFinisher.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Sunlight.Framework.Test
{
    using System;
    using System.Web;
    using SunlightUnit;

    /// <summary>
    /// Ends an async browser test exactly once, on every path.
    /// </summary>
    internal static class AsyncTestFinisher
    {
        /// <summary>
        /// Takes QUnit's async hold and returns the action that ends the test. The first call
        /// runs <paramref name="cleanup"/> and then releases the hold; later calls do nothing.
        /// A cleanup that throws is reported as a failure, and the hold is released either
        /// way. If nothing ends the test within 2 seconds, it fails with
        /// "<paramref name="waitingFor"/> never came" instead of hanging the suite.
        /// </summary>
        public static Action Start(Assert assert, string waitingFor, Action cleanup)
        {
            var done = assert.Async(1);
            bool finished = false;
            Action finish = () =>
            {
                if (finished)
                {
                    return;
                }

                finished = true;
                try
                {
                    cleanup();
                }
                catch (Exception ex)
                {
                    assert.IsTrue(false, "cleanup after " + waitingFor + " threw: " + ex.Message);
                }
                finally
                {
                    done();
                }
            };

            Globals.SetTimeout(() =>
            {
                if (!finished)
                {
                    assert.IsTrue(false, waitingFor + " never came");
                    finish();
                }
            }, 2000);

            return finish;
        }
    }
}
