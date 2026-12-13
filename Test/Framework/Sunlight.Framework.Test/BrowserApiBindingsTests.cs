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
        [Test]
        public static void ResizeObserverReportsObservedElements(Assert assert)
        {
            var doc = Window.Instance.Document;
            var kept = doc.CreateElement("div");
            kept.SetAttribute("style", "width:40px;height:30px;padding:5px;");
            var dropped = doc.CreateElement("div");
            doc.Body.AppendChild(kept);
            doc.Body.AppendChild(dropped);

            ResizeObserver observer = null;
            var finish = BrowserApiBindingsTests.Finisher(assert, "the ResizeObserver callback", () =>
            {
                observer.Disconnect();
                kept.Remove();
                dropped.Remove();
            });

            observer = new ResizeObserver((entries, self) =>
            {
                assert.StrictEqual(self, observer, "the callback gets the observer");
                assert.StrictEqual(entries.Length, 1, "the unobserved element is not reported");
                assert.StrictEqual(entries[0].Target, kept, "Target is the observed element");
                assert.StrictEqual(entries[0].ContentRect.Width.Value, 40.0, "ContentRect.Width is the content width");
                assert.StrictEqual(entries[0].ContentRect.Height.Value, 30.0, "ContentRect.Height is the content height");
                finish();
            });
            observer.Observe(kept, new ResizeObserverOptions { Box = ResizeObserverBoxOptions.BorderBox });
            observer.Observe(dropped);
            observer.Unobserve(dropped);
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
        public static void RequestIdleCallbackRunsAndCancelStopsIt(Assert assert)
        {
            int cancelledRuns = 0;
            var finish = BrowserApiBindingsTests.Finisher(assert, "the idle callback", () => { });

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

        [Test]
        public static void AttachShadowGivesShadowRoot(Assert assert)
        {
            var doc = Window.Instance.Document;
            var host = doc.CreateElement("div");
            assert.StrictEqual(host.ShadowRoot, null, "no shadow root before AttachShadow");

            var root = host.AttachShadow(new ShadowRootInit { Mode = ShadowRootMode.Open });
            assert.StrictEqual(root.Host, host, "Host is the element");
            assert.StrictEqual(root.Mode, ShadowRootMode.Open, "Mode");
            assert.StrictEqual(host.ShadowRoot, root, "ShadowRoot returns the open root");
            root.InnerHTML = "<span id=inner>in</span>";
            assert.StrictEqual(root.GetElementById("inner").TextContent, "in", "InnerHTML fills the shadow tree");
            assert.StrictEqual(root.FirstChild.TagName, "SPAN", "DocumentFragment members work on the root");

            var closedHost = doc.CreateElement("div");
            var closed = closedHost.AttachShadow(new ShadowRootInit { Mode = ShadowRootMode.Closed });
            assert.StrictEqual(closed.Mode, ShadowRootMode.Closed, "closed Mode");
            assert.StrictEqual(closed.Host, closedHost, "a closed root still knows its host");
            assert.StrictEqual(closedHost.ShadowRoot, null, "ShadowRoot is null for a closed root");
        }

        [Test]
        public static void CanvasToBlobGivesImageBlob(Assert assert)
        {
            var canvas = (CanvasElement)Window.Instance.Document.CreateElement("canvas");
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

        // Fails the test instead of hanging the suite when a callback never comes.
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
                cleanup();
                done();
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
    }
}
