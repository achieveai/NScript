//-----------------------------------------------------------------------
// <copyright file="ClipboardFileBindingsTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Sunlight.Framework.Test
{
    using System;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Web;
    using System.Web.Html;
    using SunlightUnit;

    /// <summary>
    /// The clipboard and file bindings from #239: File constructors, Blob.Text,
    /// DataTransfer.Items as a DataTransferItemList, ClipboardItem and Clipboard.Read.
    /// Async members are awaited, as callers do.
    /// </summary>
    [TestFixture]
    public class ClipboardFileBindingsTests
    {
        [Test]
        public static void FileConstructorBuildsNamedTypedFile(Assert assert)
        {
            var finisher = AsyncTestFinisher.Start(assert, "File.Text()");
            ClipboardFileBindingsTests.Run(finisher, async () =>
            {
                var file = new File(
                    ClipboardFileBindingsTests.Parts("ab", "c"),
                    "a.txt",
                    new FilePropertyBag { Type = "text/plain", LastModified = 1234 });
                assert.StrictEqual(file.Name, "a.txt", "Name");
                assert.StrictEqual(file.Type, "text/plain", "Type comes from the options");
                assert.StrictEqual(file.Size, 3, "Size counts every part");
                assert.StrictEqual(file.LastModified, 1234.0, "LastModified comes from the options");

                double before = ClipboardFileBindingsTests.Now();
                var bare = new File(ClipboardFileBindingsTests.Parts("x"), "b.bin");
                double after = ClipboardFileBindingsTests.Now();
                assert.StrictEqual(bare.Name, "b.bin", "two-argument form: Name");
                assert.StrictEqual(bare.Type, "", "two-argument form: no type");
                assert.StrictEqual(bare.Size, 1, "two-argument form: Size counts the part");
                ClipboardFileBindingsTests.AssertStampedNow(assert, bare, before, after, "two-argument form");

                assert.StrictEqual(await file.Text(), "abc", "Text() reads the parts back");
                assert.StrictEqual(await bare.Text(), "x", "two-argument form: Text() reads the part back");
            });
        }

        [Test]
        public static void BlobTextDecodesUtf8(Assert assert)
        {
            var finisher = AsyncTestFinisher.Start(assert, "Blob.Text()");
            ClipboardFileBindingsTests.Run(finisher, async () =>
            {
                var blob = new Blob(ClipboardFileBindingsTests.Parts("h\u00e9", "llo"), null);
                assert.StrictEqual(await blob.Text(), "h\u00e9llo", "Text() decodes UTF-8");
            });
        }

        [Test]
        public static void DataTransferItemsAddRemoveClear(Assert assert)
        {
            var dt = new DataTransfer();
            double before = ClipboardFileBindingsTests.Now();
            var file = new File(ClipboardFileBindingsTests.Parts("x"), "f.txt", new FilePropertyBag { Type = "text/plain" });
            double after = ClipboardFileBindingsTests.Now();
            ClipboardFileBindingsTests.AssertStampedNow(assert, file, before, after, "options without LastModified");

            var fileItem = dt.Items.Add(file);
            assert.StrictEqual(fileItem.Kind, "file", "Add(File) returns a file item");
            var textItem = dt.Items.Add("<b>hi</b>", "text/html");
            assert.StrictEqual(textItem.Kind, "string", "Add(string, type) returns a string item");
            assert.StrictEqual(textItem.Type, "text/html", "the string item has the type");

            assert.Throws(
                () => dt.Items.Add("<i>again</i>", "text/html"),
                e => ClipboardFileBindingsTests.ErrorName(e) == "NotSupportedError",
                "a second text/html Add throws NotSupportedError");
            assert.StrictEqual(dt.Items.Length, 2, "the refused Add adds nothing");
            assert.StrictEqual(dt.GetData("text/html"), "<b>hi</b>", "the refused Add keeps the first payload");

            assert.StrictEqual(dt.Items[0].GetAsFile().Name, "f.txt", "index 0 gives the file back");
            assert.StrictEqual(dt.Items[1].Kind, "string", "index 1 is the string item");
            assert.StrictEqual(dt.Items[1].Type, "text/html", "index 1 has the string's type");

            dt.Items.Remove(1);
            assert.StrictEqual(dt.Items.Length, 1, "Remove(1) drops one item");
            assert.StrictEqual(dt.Items[0].GetAsFile().Name, "f.txt", "Remove(1) leaves the file at 0");
            assert.StrictEqual(dt.GetData("text/html"), "", "Remove(1) drops the string's data");

            dt.Items.Add("<b>hi</b>", "text/html");
            dt.Items.Remove(0);
            assert.StrictEqual(dt.Items.Length, 1, "Remove(0) drops one item");
            assert.StrictEqual(dt.Items[0].Type, "text/html", "Remove(0) leaves the string item");

            dt.Items.Add(file);
            assert.StrictEqual(ClipboardFileBindingsTests.FileCount(dt), 1, "the list holds a file before Clear");
            dt.Items.Clear();
            assert.StrictEqual(dt.Items.Length, 0, "Clear drops every item");
            assert.StrictEqual(ClipboardFileBindingsTests.FileCount(dt), 0, "Clear drops the file too");
            assert.StrictEqual(dt.GetData("text/html"), "", "the data is gone");
        }

        [Test]
        public static void ClipboardItemGivesTypesAndBlobs(Assert assert)
        {
            var finisher = AsyncTestFinisher.Start(assert, "ClipboardItem.GetType");
            ClipboardFileBindingsTests.Run(finisher, async () =>
            {
                var item = ClipboardFileBindingsTests.MakeClipboardItem("copied");
                assert.StrictEqual(item.Types.Length, 1, "one type");
                assert.StrictEqual(item.Types[0], "text/plain", "Types lists the MIME type");

                Blob blob = await item.GetType("text/plain");
                assert.StrictEqual(blob.Type, "text/plain", "GetType gives a blob of that type");
                assert.StrictEqual(await blob.Text(), "copied", "the blob holds the data");

                string rejection = "no rejection";
                try
                {
                    await item.GetType("image/png");
                }
                catch (Exception ex)
                {
                    rejection = ClipboardFileBindingsTests.ErrorName(ex);
                }

                assert.StrictEqual(rejection, "NotFoundError", "awaiting GetType for a missing type throws NotFoundError");
            });
        }

        // The test runners grant clipboard-read and clipboard-write (run-qunit.mjs and
        // run-tests.js). By hand, the browser may ask first.
        [Test]
        public static void ClipboardReadGivesWrittenText(Assert assert)
        {
            var finisher = AsyncTestFinisher.Start(assert, "the clipboard round trip");
            ClipboardFileBindingsTests.Run(finisher, async () =>
            {
                var clipboard = Window.Instance.Navigator.Clipboard;
                await clipboard.WriteText("round trip");
                NativeArray<ClipboardItem> items = await clipboard.Read();
                assert.StrictEqual(items.Length, 1, "Read() gives one item");
                assert.IsTrue(items[0].Types.IndexOf("text/plain", 0) >= 0, "the item holds text/plain");
                Blob blob = await items[0].GetType("text/plain");
                assert.StrictEqual(await blob.Text(), "round trip", "Read() gives back the written text");
            });
        }

        // Runs an async test body, then ends the test. A throw or a rejected await fails it.
        private static async void Run(AsyncTestFinisher finisher, Func<Task> body)
        {
            try
            {
                await body();
            }
            catch (Exception ex)
            {
                finisher.Fail("the test body threw " + ClipboardFileBindingsTests.ErrorName(ex) + ": " + ex.Message);
                return;
            }

            finisher.Finish();
        }

        // A file made without a LastModified option is stamped with the browser clock.
        private static void AssertStampedNow(Assert assert, File file, double before, double after, string form)
        {
            assert.IsTrue(
                file.LastModified >= before && file.LastModified <= after,
                form + ": LastModified " + file.LastModified + " is the clock at construction, between " + before + " and " + after);
        }

        private static NativeArray Parts(params string[] parts)
        {
            return NativeArray.GetNativeArray(parts);
        }

        [Script("return @:Date.now();")]
        private static extern double Now();

        [Script("return dt.files.length;")]
        private static extern int FileCount(DataTransfer dt);

        // The binding has no ClipboardItem constructor, so the test builds one in script.
        // The key is set by index: a quoted key in an inline-script object literal keeps its quotes.
        [Script("var data = {}; data['text/plain'] = new @:Blob([text], { type: 'text/plain' }); return new @:ClipboardItem(data);")]
        private static extern ClipboardItem MakeClipboardItem(string text);

        [Script("return e && e.name;")]
        private static extern string ErrorName(object e);
    }
}
