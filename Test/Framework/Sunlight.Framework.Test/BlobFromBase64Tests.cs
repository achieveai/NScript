//-----------------------------------------------------------------------
// <copyright file="BlobFromBase64Tests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Sunlight.Framework.Test
{
    using System;
    using System.Threading;
    using System.Web;
    using System.Runtime.CompilerServices;
    using SunlightUnit;

    /// <summary>
    /// #311: Blob.FromBase64String wraps the Uint8Array as a single Blob part, so the blob holds
    /// the decoded binary bytes rather than decimal text of each byte.
    /// </summary>
    [TestFixture]
    public class BlobFromBase64Tests
    {
        [Test]
        public static void FromBase64StringBuildsExactByteBlobs(Assert assert)
        {
            var finisher = AsyncTestFinisher.Start(assert, "Blob.FromBase64String");
            Run(finisher, async () =>
            {
                // "Hello" -> 5 bytes. Passing the Uint8Array unwrapped gave a 14-byte text blob.
                var hello = Blob.FromBase64String("SGVsbG8=", "text/plain");
                assert.StrictEqual(hello.Size, 5, "Hello blob is 5 bytes");
                assert.StrictEqual(hello.Type, "text/plain", "content type is carried into Blob options");
                assert.StrictEqual(await hello.Text(), "Hello", "blob decodes back to Hello");

                // Binary bytes that are not UTF-8 text; their size must still equal the byte count.
                var binary = Blob.FromBase64String("AP+AB8g=", "application/octet-stream");
                assert.StrictEqual(binary.Size, 5, "binary blob size equals decoded byte count");
                assert.StrictEqual(binary.Type, "application/octet-stream", "binary content type");

                Uint8Array bytes = await ReadBytesAsync(binary);
                assert.StrictEqual(bytes.Length, 5, "binary buffer has 5 bytes");
                assert.StrictEqual(bytes[0], (byte)0, "byte 0 == 0x00");
                assert.StrictEqual(bytes[1], (byte)255, "byte 1 == 0xFF");
                assert.StrictEqual(bytes[2], (byte)128, "byte 2 == 0x80");
                assert.StrictEqual(bytes[3], (byte)7, "byte 3 == 0x07");
                assert.StrictEqual(bytes[4], (byte)200, "byte 4 == 0xC8");

                // Default contentType and empty payload.
                var empty = Blob.FromBase64String("");
                assert.StrictEqual(empty.Size, 0, "empty base64 gives a 0-byte blob");
                assert.StrictEqual(empty.Type, "", "default contentType is empty string");

                var single = Blob.FromBase64String("QQ==");
                assert.StrictEqual(single.Size, 1, "single byte base64 gives a 1-byte blob");
                assert.StrictEqual(await single.Text(), "A", "single byte decodes to 'A'");
            });
        }

        [Script("return blob.arrayBuffer().then(function(buf) { return new @:Uint8Array(buf); });")]
        private static extern Task<Uint8Array> ReadBytesAsync(Blob blob);

        private static async void Run(AsyncTestFinisher finisher, Func<Task> body)
        {
            try
            {
                await body();
            }
            catch (Exception ex)
            {
                finisher.Fail("the test body threw: " + ex.Message);
                return;
            }

            finisher.Finish();
        }
    }
}
