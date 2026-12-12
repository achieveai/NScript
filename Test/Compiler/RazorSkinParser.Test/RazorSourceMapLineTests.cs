using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NScript.Converter;
using NScript.Converter.TypeSystemConverter;
using NScript.RazorSkin;

namespace RazorSkinParser.Test
{
    /// <summary>
    /// Issue #90: a binding's getter must map to the binding's own template line, not to the
    /// template's first line or to the enclosing @foreach. Builds the Sunlight.Framework.UI.Test
    /// skins, decodes the source map and checks known lines. Needs the Debug framework build.
    /// </summary>
    [TestClass]
    public class RazorSourceMapLineTests
    {
        private static (string[] Js, List<Segment> Segments) built;

        [ClassInitialize]
        public static void BuildSkins(TestContext _)
        {
            var clrContext = UiTestAssemblies.Load();
            var (js, map) = UiTestAssemblies.BuildWithMap(
                new RazorTemplatingPlugin(), clrContext,
                new RuntimeScopeManager(new ConverterContext(clrContext, null, null)));
            built = (js.Split('\n'), Decode(map));
        }

        [TestMethod]
        public void ForeachItemBindings_MapToTheirOwnLines()
        {
            // RazorForeachBindings.skin.cshtml: @foreach on line 4, @item.Name on 7,
            // @item.IsComplete on 8, class="@(item.IsComplete ? "done" : "pending")" on 9.
            var lines = MappedLines("RazorForeachBindings.skin.cshtml");

            lines.Should().Contain(new[] { 4, 7, 8, 9 },
                "each binding's getter maps to its line, and the collection getter to the @foreach line");
        }

        [TestMethod]
        public void TernaryAttributeGetter_MapsToItsLine()
        {
            // Line 9: <span class="@(item.IsComplete ? "done" : "pending")">status</span>
            var getterLines = JsLinesWhere(line => line.Contains("\"done") && line.Contains("\"pending"));
            getterLines.Should().NotBeEmpty("the ternary getter must be emitted");

            foreach (var jsLine in getterLines)
            {
                SourceLinesOn(jsLine, "RazorForeachBindings.skin.cshtml").Should().Equal(new[] { 9 },
                    "the ternary getter must map to the attribute's line only");
            }
        }

        [TestMethod]
        public void TopLevelAndIfBindings_MapToTheirOwnLines()
        {
            // RazorTodoApp.skin.cshtml: @Model.Count on line 5, @foreach on 8, @if (item.IsComplete) on 10.
            MappedLines("RazorTodoApp.skin.cshtml").Should().Contain(new[] { 5, 8, 10 });

            // RazorIfBindings.skin.cshtml: @if (Model.IsActive) on line 4, @Model.Name inside it on 6.
            MappedLines("RazorIfBindings.skin.cshtml").Should().Contain(new[] { 4, 6 });
        }

        [TestMethod]
        public void EventHandlerWrappers_MapToTheirLines()
        {
            // Line 4 holds only the handler: a method group in one template, a lambda in the other.
            MappedLines("RazorEventClick.skin.cshtml").Should().Contain(4);
            MappedLines("RazorEventLambda.skin.cshtml").Should().Contain(4);
        }

        [TestMethod]
        public void NoMapping_HasANegativeColumn()
        {
            // Razor columns are 0-based; a sub-control at the start of a line used to map to column -1.
            built.Segments.Where(s => s.SourceColumn < 0).Select(s => s.Source + ":" + s.SourceLine)
                .Should().BeEmpty("a source map column is never negative");
        }

        private static SortedSet<int> MappedLines(string template)
            => new SortedSet<int>(built.Segments.Where(s => s.Source.EndsWith(template, StringComparison.Ordinal))
                .Select(s => s.SourceLine));

        private static int[] JsLinesWhere(Func<string, bool> predicate)
            => Enumerable.Range(0, built.Js.Length).Where(i => predicate(built.Js[i])).ToArray();

        private static int[] SourceLinesOn(int jsLine, string template)
            => built.Segments.Where(s => s.JsLine == jsLine && s.Source.EndsWith(template, StringComparison.Ordinal))
                .Select(s => s.SourceLine).Distinct().ToArray();

        /// <summary>A mapping: 0-based generated line to a 1-based source line and 0-based column.</summary>
        private record Segment(int JsLine, string Source, int SourceLine, int SourceColumn);

        private static List<Segment> Decode(string mapJson)
        {
            using var doc = JsonDocument.Parse(mapJson);
            var sources = doc.RootElement.GetProperty("sources").EnumerateArray().Select(s => s.GetString()).ToList();
            var segments = new List<Segment>();
            int file = 0, line = 0, column = 0, jsLine = 0;
            foreach (var group in doc.RootElement.GetProperty("mappings").GetString().Split(';'))
            {
                foreach (var segment in group.Split(',').Where(s => s.Length > 0))
                {
                    var fields = DecodeVlq(segment);
                    if (fields.Count >= 4)
                    {
                        file += fields[1];
                        line += fields[2];
                        column += fields[3];
                        segments.Add(new Segment(jsLine, sources[file], line + 1, column));
                    }
                }

                jsLine++;
            }

            return segments;
        }

        private static List<int> DecodeVlq(string segment)
        {
            const string Base64 = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/";
            var values = new List<int>();
            int value = 0, shift = 0;
            foreach (var c in segment)
            {
                var digit = Base64.IndexOf(c);
                value |= (digit & 31) << shift;
                if ((digit & 32) != 0)
                {
                    shift += 5;
                    continue;
                }

                values.Add((value & 1) != 0 ? -(value >> 1) : value >> 1);
                value = 0;
                shift = 0;
            }

            return values;
        }
    }
}
