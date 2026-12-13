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
    /// </summary>
    [TestFixture]
    public class ClipboardFileBindingsTests
    {
        [Test]
        public static void FileConstructorBuildsNamedTypedFile(Assert assert)
        {
            var finish = ClipboardFileBindingsTests.Finisher(assert, "File.Text()");
            var file = new File(
                ClipboardFileBindingsTests.Parts("ab", "c"),
                "a.txt",
                new FilePropertyBag { Type = "text/plain", LastModified = 1234 });
            assert.StrictEqual(file.Name, "a.txt", "Name");
            assert.StrictEqual(file.Type, "text/plain", "Type comes from the options");
            assert.StrictEqual(file.Size, 3, "Size counts every part");
            assert.StrictEqual(file.LastModified, 1234.0, "LastModified comes from the options");

            var bare = new File(ClipboardFileBindingsTests.Parts("x"), "b.bin");
            assert.StrictEqual(bare.Name, "b.bin", "two-argument form: Name");
            assert.StrictEqual(bare.Type, "", "two-argument form: no type");

            ClipboardFileBindingsTests.AsPromise(file.Text()).Then(text =>
            {
                assert.StrictEqual(text, "abc", "Text() reads the parts back");
                finish();
            });
        }

        [Test]
        public static void BlobTextDecodesUtf8(Assert assert)
        {
            var finish = ClipboardFileBindingsTests.Finisher(assert, "Blob.Text()");
            var blob = new Blob(ClipboardFileBindingsTests.Parts("h\u00e9", "llo"), null);
            ClipboardFileBindingsTests.AsPromise(blob.Text()).Then(text =>
            {
                assert.StrictEqual(text, "h\u00e9llo", "Text() decodes UTF-8");
                finish();
            });
        }

        [Test]
        public static void DataTransferItemsAddRemoveClear(Assert assert)
        {
            var dt = new DataTransfer();
            var file = new File(ClipboardFileBindingsTests.Parts("x"), "f.txt", new FilePropertyBag { Type = "text/plain" });

            var fileItem = dt.Items.Add(file);
            assert.StrictEqual(fileItem.Kind, "file", "Add(File) returns a file item");
            var textItem = dt.Items.Add("<b>hi</b>", "text/html");
            assert.StrictEqual(textItem.Kind, "string", "Add(string, type) returns a string item");
            assert.StrictEqual(textItem.Type, "text/html", "the string item has the type");

            assert.StrictEqual(dt.Items.Length, 2, "Length counts both");
            assert.StrictEqual(dt.Items[0].GetAsFile().Name, "f.txt", "the indexer gives the file back");
            assert.StrictEqual(dt.GetData("text/html"), "<b>hi</b>", "GetData reads the added string");

            dt.Items.Remove(0);
            assert.StrictEqual(dt.Items.Length, 1, "Remove drops one item");
            assert.StrictEqual(dt.Items[0].Type, "text/html", "the string item is left");

            dt.Items.Clear();
            assert.StrictEqual(dt.Items.Length, 0, "Clear drops every item");
            assert.StrictEqual(dt.GetData("text/html"), "", "the data is gone");
        }

        [Test]
        public static void ClipboardItemGivesTypesAndBlobs(Assert assert)
        {
            var finishFound = ClipboardFileBindingsTests.Finisher(assert, "GetType for a held type");
            var finishMissing = ClipboardFileBindingsTests.Finisher(assert, "GetType for a missing type");
            var item = ClipboardFileBindingsTests.MakeClipboardItem("copied");
            assert.StrictEqual(item.Types.Length, 1, "one type");
            assert.StrictEqual(item.Types[0], "text/plain", "Types lists the MIME type");

            ClipboardFileBindingsTests.AsPromise(item.GetType("text/plain")).Then(blob =>
            {
                assert.StrictEqual(blob.Type, "text/plain", "GetType gives a blob of that type");
                ClipboardFileBindingsTests.AsPromise(blob.Text()).Then(text =>
                {
                    assert.StrictEqual(text, "copied", "the blob holds the data");
                    finishFound();
                });
            });

            ClipboardFileBindingsTests.AsPromise(item.GetType("image/png")).Then<object>(
                blob =>
                {
                    assert.IsTrue(false, "GetType for a missing type must reject");
                    finishMissing();
                },
                error =>
                {
                    assert.StrictEqual(ClipboardFileBindingsTests.ErrorName(error), "NotFoundError", "GetType rejects for a missing type");
                    finishMissing();
                });
        }

        // The test runners grant clipboard-read and clipboard-write (run-qunit.mjs and
        // run-tests.js). By hand, the browser may ask first.
        [Test]
        public static void ClipboardReadGivesWrittenText(Assert assert)
        {
            var finish = ClipboardFileBindingsTests.Finisher(assert, "the clipboard round trip");
            var clipboard = Window.Instance.Navigator.Clipboard;
            Action<object> fail = error =>
            {
                assert.IsTrue(false, "the clipboard refused: " + ClipboardFileBindingsTests.ErrorName(error));
                finish();
            };

            ClipboardFileBindingsTests.AsPromise(clipboard.WriteText("round trip")).Then<object>(
                () =>
                {
                    ClipboardFileBindingsTests.AsPromise(clipboard.Read()).Then<object>(
                        items =>
                        {
                            assert.StrictEqual(items.Length, 1, "Read() gives one item");
                            assert.IsTrue(items[0].Types.IndexOf("text/plain", 0) >= 0, "the item holds text/plain");
                            ClipboardFileBindingsTests.AsPromise(items[0].GetType("text/plain")).Then(blob =>
                            {
                                ClipboardFileBindingsTests.AsPromise(blob.Text()).Then(text =>
                                {
                                    assert.StrictEqual(text, "round trip", "Read() gives back the written text");
                                    finish();
                                });
                            });
                        },
                        fail);
                },
                fail);
        }

        // Fails the test instead of hanging the suite when a callback never comes.
        private static Action Finisher(Assert assert, string waitingFor)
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

        private static NativeArray Parts(params string[] parts)
        {
            return NativeArray.GetNativeArray(parts);
        }

        [Script("return t;")]
        private static extern Promise<T> AsPromise<T>(Task<T> t);

        [Script("return t;")]
        private static extern Promise AsPromise(Task t);

        // The binding has no ClipboardItem constructor, so the test builds one in script.
        // The key is set by index: a quoted key in an inline-script object literal keeps its quotes.
        [Script("var data = {}; data['text/plain'] = new @:Blob([text], { type: 'text/plain' }); return new @:ClipboardItem(data);")]
        private static extern ClipboardItem MakeClipboardItem(string text);

        [Script("return e && e.name;")]
        private static extern string ErrorName(object e);
    }
}
