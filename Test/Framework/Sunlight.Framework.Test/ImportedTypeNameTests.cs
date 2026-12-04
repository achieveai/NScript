//-----------------------------------------------------------------------
// <copyright file="ImportedTypeNameTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Sunlight.Framework.Test
{
    using System;
    using System.Runtime.CompilerServices;
    using System.Web.Html;
    using System.Web.Html.Graphics;
    using SunlightUnit;

    /// <summary>
    /// An imported type must name the browser's own constructor; a wrong name stops the bundle or throws where it is used.
    /// </summary>
    [TestFixture]
    public class ImportedTypeNameTests
    {
        [Test]
        public static void CanvasTypesNameBrowserConstructors(Assert assert)
        {
            var canvas = (CanvasElement)Window.Instance.Document.CreateElement("canvas");
            var context = (CanvasContext2D)canvas.GetContext("2d");
            var gradient = context.CreateLinearGradient(0, 0, 1, 1);
            var pattern = context.CreatePattern(canvas, "repeat");
            assert.StrictEqual(typeof(CanvasContext2D), ConstructorOf(context), "CanvasContext2D");
            assert.StrictEqual(typeof(Gradient), ConstructorOf(gradient), "Gradient");
            assert.StrictEqual(typeof(Pattern), ConstructorOf(pattern), "Pattern");
        }

        [Test]
        public static void NodeCollectionNamesBrowserConstructor(Assert assert)
        {
            var table = (TableElement)Window.Instance.Document.CreateElement("table");
            assert.StrictEqual(typeof(NodeCollection), ConstructorOf(table.Rows), "NodeCollection");
        }

        [Test]
        public static void Uint16ArrayNamesBrowserConstructor(Assert assert)
        {
            var array = new Uint16Array(1);
            array[0] = 65535;
            assert.StrictEqual((int)array[0], 65535, "Uint16Array");
        }

        [Test]
        public static void MarkedEnumsAreEnums(Assert assert)
        {
            assert.StrictEqual(Same(ExtendedOnly.B).ToString() + $"{Same(ExtendedOnly.B)}" + (object)ExtendedOnly.B, "B11", "Extended");
            assert.StrictEqual(Same(ImportedOnly.B).ToString() + $"{Same(ImportedOnly.B)}" + (object)ImportedOnly.B, "B11", "ImportedType");
            assert.StrictEqual(Same(JsonOnly.B).ToString() + $"{Same(JsonOnly.B)}" + (object)JsonOnly.B, "B11", "JsonType");
            object box = Same(JsonOnly.B);
            object text = "1";
            assert.StrictEqual(text is JsonOnly, false, "JsonType is");
            assert.StrictEqual(text is JsonOnly[], false, "JsonType array is");
            assert.StrictEqual((int)(JsonOnly)box, 1, "JsonType unboxed");
            assert.StrictEqual(Same(Named.B).ToString(), "B", "a plain enum keeps its names");
            assert.StrictEqual(((Named)7).ToString(), "7", "a plain enum's unnamed value");
        }

        private static T Same<T>(T value) => value;

        [Extended]
        private enum ExtendedOnly { A, B }

        [ImportedType]
        private enum ImportedOnly { A, B }

        [JsonType]
        private enum JsonOnly { A, B }

        private enum Named { A, B }

        [Script("return value.constructor;")]
        private static extern Type ConstructorOf(object value);
    }
}
