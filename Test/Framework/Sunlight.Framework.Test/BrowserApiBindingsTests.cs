//-----------------------------------------------------------------------
// <copyright file="BrowserApiBindingsTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Sunlight.Framework.Test
{
    using System;
    using System.Runtime.CompilerServices;
    using System.Web;
    using System.Web.Html;
    using SunlightUnit;

    /// <summary>
    /// The "Other" browser bindings from #239: ResizeObserver, DOMParser, requestIdleCallback,
    /// shadow DOM, canvas toBlob and window.onerror. Each drives the real browser API.
    /// </summary>
    [TestFixture]
    public class BrowserApiBindingsTests
    {
        // A padding change moves the border box but not the content box, so only an
        // observer that really asked for "border-box" gets a second notification.
        [Test]
        public static void ResizeObserverBorderBoxReportsPaddingChange(Assert assert)
        {
            var box = BrowserApiBindingsTests.AttachBox("width:40px;height:30px;padding:5px;");
            ResizeObserver observer = null;
            var finish = BrowserApiBindingsTests.Finisher(assert, "the border-box notification for the padding change", () =>
            {
                try
                {
                    observer.Disconnect();
                }
                finally
                {
                    box.Remove();
                }
            });

            int calls = 0;
            observer = new ResizeObserver((entries, self) =>
            {
                calls++;
                assert.StrictEqual(entries[0].Target, box, "call " + calls + ": Target");
                assert.StrictEqual(entries[0].ContentRect.Width.Value, 40.0, "call " + calls + ": ContentRect.Width is the content width");
                assert.StrictEqual(entries[0].ContentRect.Height.Value, 30.0, "call " + calls + ": ContentRect.Height is the content height");
                if (calls == 1)
                {
                    BrowserApiBindingsTests.NextFrame(() => box.SetAttribute("style", "width:40px;height:30px;padding:9px;"));
                }
                else
                {
                    finish();
                }
            });
            observer.Observe(box, new ResizeObserverOptions { Box = ResizeObserverBoxOptions.BorderBox });
        }

        // Each stop operation is checked against an observation that is still running, so a
        // no-op Observe, Unobserve or Disconnect fails instead of passing by silence.
        [Test]
        public static void ResizeObserverUnobserveAndDisconnectStopReports(Assert assert)
        {
            var kept = BrowserApiBindingsTests.AttachBox("width:10px;height:10px;");
            var dropped = BrowserApiBindingsTests.AttachBox("width:10px;height:10px;");
            ResizeObserver observer = null;
            ResizeObserver control = null;
            var finish = BrowserApiBindingsTests.Finisher(assert, "the ResizeObserver lifecycle", () =>
            {
                try
                {
                    observer.Disconnect();
                    control.Disconnect();
                }
                finally
                {
                    kept.Remove();
                    dropped.Remove();
                }
            });

            int observerCalls = 0;
            int callsAfterDisconnect = 0;
            bool disconnected = false;
            observer = new ResizeObserver((entries, self) =>
            {
                if (disconnected)
                {
                    callsAfterDisconnect++;
                    return;
                }

                observerCalls++;
                if (observerCalls == 1)
                {
                    assert.StrictEqual(self, observer, "the callback gets the observer");
                    assert.StrictEqual(entries.Length, 2, "one-argument Observe reports both elements");
                    assert.StrictEqual(entries[0].Target, kept, "the first entry is the first observed element");
                    assert.StrictEqual(entries[1].Target, dropped, "the second entry is the second observed element");

                    observer.Unobserve(dropped);
                    BrowserApiBindingsTests.NextFrame(() =>
                    {
                        kept.SetAttribute("style", "width:20px;height:10px;");
                        dropped.SetAttribute("style", "width:20px;height:10px;");
                    });
                }
                else
                {
                    assert.StrictEqual(entries.Length, 1, "after Unobserve only the still-observed element is reported");
                    assert.StrictEqual(entries[0].Target, kept, "the still-observed element is reported");

                    observer.Disconnect();
                    disconnected = true;
                    BrowserApiBindingsTests.NextFrame(() => control.Observe(kept));
                }
            });

            // The control is made after the observer, so in each frame the browser reports to
            // the observer first; when the control sees a resize, the observer would have too.
            int controlCalls = 0;
            control = new ResizeObserver((entries, self) =>
            {
                controlCalls++;
                if (controlCalls == 1)
                {
                    BrowserApiBindingsTests.NextFrame(() => kept.SetAttribute("style", "width:30px;height:10px;"));
                }
                else
                {
                    assert.StrictEqual(entries[0].ContentRect.Width.Value, 30.0, "the control sees the resize");
                    assert.StrictEqual(callsAfterDisconnect, 0, "Disconnect stops reports for the observer");
                    finish();
                }
            });

            observer.Observe(kept);
            observer.Observe(dropped);
        }

        [Test]
        public static void DomParserParsesIntoNewDocument(Assert assert)
        {
            var parsed = new DOMParser().ParseFromString("<p id=x>hi</p>", DOMParserMimeType.TextHtml);
            assert.StrictEqual(parsed.GetElementById("x").TextContent, "hi", "the parsed element has the text");
            assert.IsTrue(parsed != Window.Instance.Document, "the result is a new document");
            assert.StrictEqual(Window.Instance.Document.GetElementById("x"), null, "the page is untouched");
        }

        [Test]
        public static void RequestIdleCallbackForwardsTimeoutAndCancelStopsIt(Assert assert)
        {
            int cancelledRuns = 0;
            var finish = BrowserApiBindingsTests.Finisher(assert, "the idle callback", () => { });

            // The spy records the options each native call gets, then calls the real one.
            var spy = BrowserApiBindingsTests.SpyOnRequestIdleCallback();
            try
            {
                int cancelled = Globals.RequestIdleCallback(deadline => cancelledRuns++);
                Globals.CancelIdleCallback(cancelled);
                Globals.RequestIdleCallback(
                    deadline =>
                    {
                        assert.IsTrue(deadline.TimeRemaining() >= 0, "TimeRemaining() is a number of milliseconds");
                        assert.IsTrue(BrowserApiBindingsTests.IsBoolean(deadline.DidTimeout), "DidTimeout is a boolean");

                        // Idle callbacks run in request order, so this later one runs after the
                        // cancelled one would have.
                        Globals.RequestIdleCallback(later =>
                        {
                            assert.StrictEqual(cancelledRuns, 0, "the cancelled callback never ran");
                            finish();
                        });
                    },
                    new IdleRequestOptions { Timeout = 500 });
            }
            finally
            {
                BrowserApiBindingsTests.RestoreRequestIdleCallback(spy);
            }

            assert.StrictEqual(BrowserApiBindingsTests.OptionsJsonAt(spy, 0), "undefined", "the one-argument overload passes no options");
            assert.StrictEqual(BrowserApiBindingsTests.OptionsJsonAt(spy, 1), "{\"timeout\":500}", "the options reach the native call as { timeout: 500 }");
        }

        [Test]
        public static void AttachShadowGivesShadowRoot(Assert assert)
        {
            var doc = Window.Instance.Document;
            var host = doc.CreateElement("div");
            assert.StrictEqual(host.ShadowRoot, null, "no shadow root before AttachShadow");

            // Every member the facade declares is used here against the native root, so a
            // member the native ShadowRoot lacks fails this test.
            var root = host.AttachShadow(new ShadowRootInit { Mode = ShadowRootMode.Open });
            assert.StrictEqual(root.Host, host, "Host is the element");
            assert.StrictEqual(root.Mode, ShadowRootMode.Open, "Mode");
            assert.StrictEqual(host.ShadowRoot, root, "ShadowRoot returns the open root");

            // FirstChild and LastChild are nodes: here a text node and a comment.
            root.InnerHTML = "lead<span id=inner>in</span><!--tail-->";
            assert.StrictEqual(root.GetElementById("inner").TextContent, "in", "InnerHTML fills the shadow tree");
            assert.IsTrue(root.FirstChild.NodeType == ElementType.Text, "FirstChild can be a text node");
            assert.StrictEqual(root.FirstChild.NodeValue, "lead", "the text node's value");
            assert.IsTrue(root.LastChild.NodeType == ElementType.Comment, "LastChild can be a comment");
            assert.StrictEqual(root.LastChild.NodeValue, "tail", "the comment's value");

            var added = root.AppendChild(doc.CreateElement("b"));
            assert.StrictEqual(root.LastChild, added, "AppendChild adds at the end");
            var lead = root.FirstChild;
            var inserted = root.InsertBefore(doc.CreateElement("i"), lead);
            assert.StrictEqual(root.FirstChild, inserted, "InsertBefore puts the node before the reference child");
            assert.StrictEqual(inserted.NextSibling, lead, "the reference child follows it");
            assert.StrictEqual(root.QuerySelector("span"), root.GetElementById("inner"), "QuerySelector finds the span");
            assert.StrictEqual(root.QuerySelector("em"), null, "QuerySelector gives null when nothing matches");

            var closedHost = doc.CreateElement("div");
            var closed = closedHost.AttachShadow(new ShadowRootInit { Mode = ShadowRootMode.Closed });
            assert.StrictEqual(closed.Mode, ShadowRootMode.Closed, "closed Mode");
            assert.StrictEqual(closed.Host, closedHost, "a closed root still knows its host");
            assert.StrictEqual(closedHost.ShadowRoot, null, "ShadowRoot is null for a closed root");
        }

        [Test]
        public static void CanvasToBlobGivesImageBlobOrNull(Assert assert)
        {
            var doc = Window.Instance.Document;
            var canvas = (CanvasElement)doc.CreateElement("canvas");
            canvas.Width = 2;
            canvas.Height = 2;

            var finishPng = BrowserApiBindingsTests.Finisher(assert, "the PNG blob", () => { });
            canvas.ToBlob(blob =>
            {
                assert.StrictEqual(blob.Type, "image/png", "the default type is PNG");
                assert.IsTrue(blob.Size > 0, "the PNG blob has bytes");
                finishPng();
            });

            var finishJpeg = BrowserApiBindingsTests.Finisher(assert, "the JPEG blob", () => { });
            canvas.ToBlob(
                blob =>
                {
                    assert.StrictEqual(blob.Type, "image/jpeg", "the type argument is used");
                    finishJpeg();
                },
                "image/jpeg");

            var finishFallback = BrowserApiBindingsTests.Finisher(assert, "the fallback blob", () => { });
            canvas.ToBlob(
                blob =>
                {
                    assert.StrictEqual(blob.Type, "image/png", "a type the browser cannot encode gives PNG");
                    finishFallback();
                },
                "image/x-unsupported");

            // A canvas with no pixels cannot be encoded: the callback still runs, with null.
            var empty = (CanvasElement)doc.CreateElement("canvas");
            empty.Width = 0;
            empty.Height = 0;
            var finishNull = BrowserApiBindingsTests.Finisher(assert, "the null blob for a zero-size canvas", () => { });
            empty.ToBlob(blob =>
            {
                assert.StrictEqual(blob, (Blob)null, "a zero-size canvas gives null");
                finishNull();
            });
        }

        // QUnit 2.2 reports uncaught errors through window.onerror, so the test swaps its
        // handler out while the error is thrown and puts it back.
        [Test]
        public static void WindowOnErrorHandlerGetsUncaughtError(Assert assert)
        {
            var window = Window.Instance;
            var previous = window.OnErrorHandler;
            var thrown = new Exception("boom");
            var finish = BrowserApiBindingsTests.Finisher(assert, "the window.onerror call", () =>
            {
                window.OnErrorHandler = previous;
            });

            OnErrorEventHandler handler = (message, source, line, column, error) =>
            {
                assert.StrictEqual(error, (object)thrown, "the handler gets the thrown error");
                assert.IsTrue(message != null && message.Length > 0, "the handler gets a message");
                assert.IsTrue(line > 0, "the handler gets the line");
                finish();
                return true;
            };

            window.OnErrorHandler = handler;
            assert.StrictEqual(window.OnErrorHandler, handler, "the handler reads back");
            Globals.SetTimeout(() => { throw thrown; }, 0);
        }

        // A size change made inside a ResizeObserver callback is reported a frame late with a
        // "loop completed with undelivered notifications" error, which QUnit counts as a
        // failure. So the tests change sizes and observations in the next frame instead.
        private static void NextFrame(Action action)
        {
            Globals.RequestAnimationFrame(action);
        }

        private static Element AttachBox(string style)
        {
            var doc = Window.Instance.Document;
            var box = doc.CreateElement("div");
            box.SetAttribute("style", style);
            doc.Body.AppendChild(box);
            return box;
        }

        // Fails the test instead of hanging the suite when a callback never comes. A cleanup
        // that throws is reported as a failure, and QUnit's hold is released either way.
        private static Action Finisher(Assert assert, string waitingFor, Action cleanup)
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

        [Script("return typeof b === 'boolean';")]
        private static extern bool IsBoolean(bool b);

        [Script("var real = window.requestIdleCallback; var seen = []; window.requestIdleCallback = function (callback, options) { seen.push(options); return real.call(window, callback, options); }; seen.restore = function () { window.requestIdleCallback = real; }; return seen;")]
        private static extern object SpyOnRequestIdleCallback();

        [Script("spy.restore();")]
        private static extern void RestoreRequestIdleCallback(object spy);

        [Script("return index < spy.length ? @:String(@:JSON.stringify(spy[index])) : 'no call';")]
        private static extern string OptionsJsonAt(object spy, int index);
    }
}
