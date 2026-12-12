using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NScript.Converter;
using NScript.Converter.TypeSystemConverter;
using NScript.RazorSkin;

namespace RazorSkinParser.Test
{
    /// <summary>
    /// Issue #90: a binding's getter and an event's handler must map to their own template line,
    /// not to the template's first line or to the enclosing @foreach. Builds the
    /// Sunlight.Framework.UI.Test skins, decodes the source map and checks the mapping that covers
    /// each generated getter or handler call. The framework and UI test builds must match this
    /// test assembly's configuration (Debug or Release).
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
        public void ForeachCollectionGetter_MapsToForeachLine()
        {
            // RazorForeachBindings.skin.cshtml line 4: @foreach (var item in Model.Items)
            const string template = "RazorForeachBindings.skin.cshtml";
            var line = SingleLine(template, l => l.Contains("return ") && l.Contains("Items"));

            MappingAt(line, "return ").Should().Be((template, 4));
        }

        [TestMethod]
        public void ForeachItemGetters_MapToTheirOwnLines()
        {
            // Line 7: @item.Name; line 8: @item.IsComplete.
            const string template = "RazorForeachBindings.skin.cshtml";
            var name = SingleLine(template, l => l.Contains("return ") && l.Contains("Name"));
            var isComplete = SingleLine(template, l => l.Contains("return ") && l.Contains("IsComplete") && !l.Contains("?"));

            MappingAt(name, "return ").Should().Be((template, 7));
            MappingAt(isComplete, "return ").Should().Be((template, 8));
        }

        [TestMethod]
        public void TernaryAttributeGetter_MapsToItsLine()
        {
            // Line 9: <span class="@(item.IsComplete ? "done" : "pending")">status</span>
            const string template = "RazorForeachBindings.skin.cshtml";
            var line = SingleLine(template, l => l.Contains("\"done\"") && l.Contains("\"pending\""));

            MappingAt(line, "return ").Should().Be((template, 9));
            MappingAt(line, "?").Should().Be((template, 9));
            MappingAt(line, "\"done\"").Should().Be((template, 9));
        }

        [TestMethod]
        public void IfPredicateGetters_MapToIfLine()
        {
            // RazorTodoApp.skin.cshtml line 10: @if (item.IsComplete), inside @foreach.
            var inLoop = SingleLine("RazorTodoApp.skin.cshtml", l => l.Contains("return ") && l.Contains("IsComplete"));
            MappingAt(inLoop, "return ").Should().Be(("RazorTodoApp.skin.cshtml", 10));

            // RazorIfBindings.skin.cshtml line 4: @if (Model.IsActive), at the top level.
            var topLevel = SingleLine("RazorIfBindings.skin.cshtml", l => l.Contains("return ") && l.Contains("IsActive"));
            MappingAt(topLevel, "return ").Should().Be(("RazorIfBindings.skin.cshtml", 4));
        }

        [TestMethod]
        public void MethodGroupHandler_WrapperAndCall_MapToItsLine()
        {
            // RazorEventClick.skin.cshtml line 4: onclick="@Model.IncrementClick"
            AssertHandlerMapsTo("RazorEventClick.skin.cshtml", "incrementclick(", 4);
        }

        [TestMethod]
        public void LambdaHandler_WrapperAndCall_MapToItsLine()
        {
            // RazorEventLambda.skin.cshtml line 4: onclick="@((e) => Model.IncrementClick())"
            AssertHandlerMapsTo("RazorEventLambda.skin.cshtml", "incrementclick(", 4);
        }

        [TestMethod]
        public void ItemArgumentHandlers_WrapperAndCall_MapToTheirLines()
        {
            // AwbR147NestedHandler.skin.cshtml: Model.OpenTab(item) on 6, Model.OpenTab(tab) on 10,
            // Model.OpenTab(item) from the inner loop on 11.
            const string template = "AwbR147NestedHandler.skin.cshtml";
            var calls = LinesOf(template, l => l.IndexOf("opentab(", StringComparison.OrdinalIgnoreCase) >= 0);
            calls.Select(call => MappingAt(call, "opentab(").Line).Should().Equal(6, 10, 11);
            foreach (var call in calls)
            {
                MappingAt(WrapperOf(call), "return ").Should().Be(MappingAt(call, "opentab("),
                    "the handler's wrapper maps where its call does");
            }
        }

        [TestMethod]
        public void NoMapping_HasANegativeColumn()
        {
            // Razor columns are 0-based; a sub-control at the start of a line used to map to column -1.
            built.Segments.Where(s => s.SourceColumn < 0).Select(s => s.Source + ":" + s.SourceLine)
                .Should().BeEmpty("a source map column is never negative");
        }

        private static void AssertHandlerMapsTo(string template, string call, int line)
        {
            var callLine = SingleLine(template, l => l.IndexOf(call, StringComparison.OrdinalIgnoreCase) >= 0);
            MappingAt(callLine, call).Should().Be((template, line), "the handler call maps to the event's line");
            MappingAt(WrapperOf(callLine), "return ").Should().Be((template, line), "the outer wrapper maps to the event's line");
        }

        /// <summary>The generated lines of <paramref name="template"/>'s factory function.</summary>
        private static IEnumerable<int> FactoryLines(string template)
        {
            var name = template.Substring(0, template.IndexOf('.'));
            var start = Array.FindIndex(built.Js, l => Regex.IsMatch(l, @"^function " + name + @"_factory\b"));
            start.Should().BeGreaterOrEqualTo(0, "the skin factory of " + template + " must be emitted");
            var end = Array.FindIndex(built.Js, start + 1, l => l.StartsWith("function ", StringComparison.Ordinal));
            return Enumerable.Range(start, (end < 0 ? built.Js.Length : end) - start);
        }

        private static int[] LinesOf(string template, Func<string, bool> predicate)
            => FactoryLines(template).Where(i => predicate(built.Js[i])).ToArray();

        private static int SingleLine(string template, Func<string, bool> predicate)
        {
            var lines = LinesOf(template, predicate);
            lines.Should().HaveCount(1, "exactly one generated line of " + template + " must match");
            return lines[0];
        }

        /// <summary>The nearest line at or above <paramref name="callLine"/> that returns the handler.</summary>
        private static int WrapperOf(int callLine)
        {
            for (int i = callLine; i >= 0; i--)
                if (built.Js[i].Contains("return function"))
                    return i;
            throw new AssertFailedException("no wrapper above generated line " + callLine);
        }

        /// <summary>
        /// The template and 1-based line of the mapping that covers the first <paramref name="token"/>
        /// on generated line <paramref name="jsLine"/>: the last segment at or before its column.
        /// </summary>
        private static (string Template, int Line) MappingAt(int jsLine, string token)
        {
            var column = built.Js[jsLine].IndexOf(token, StringComparison.OrdinalIgnoreCase);
            column.Should().BeGreaterOrEqualTo(0, "'" + token + "' must be on generated line " + jsLine);
            var segment = built.Segments
                .Where(s => s.JsLine == jsLine && s.JsColumn <= column)
                .OrderBy(s => s.JsColumn)
                .LastOrDefault();
            segment.Should().NotBeNull("generated line " + jsLine + " must be mapped at column " + column);
            if (!segment.MapsToSource)
                return (null, 0);
            return (segment.Source.Substring(segment.Source.LastIndexOf('/') + 1), segment.SourceLine);
        }

        /// <summary>
        /// A mapping from a 0-based generated line and column. A source mapping carries the
        /// source, its 1-based line and 0-based column; a generated-only one carries none.
        /// </summary>
        private record Segment(int JsLine, int JsColumn, bool MapsToSource, string Source, int SourceLine, int SourceColumn);

        private static List<Segment> Decode(string mapJson)
        {
            using var doc = JsonDocument.Parse(mapJson);
            var sources = doc.RootElement.GetProperty("sources").EnumerateArray().Select(s => s.GetString()).ToList();
            var segments = new List<Segment>();
            int file = 0, line = 0, column = 0, jsLine = 0;
            foreach (var group in doc.RootElement.GetProperty("mappings").GetString().Split(';'))
            {
                int jsColumn = 0;
                foreach (var segment in group.Split(',').Where(s => s.Length > 0))
                {
                    var fields = DecodeVlq(segment);
                    jsColumn += fields[0];
                    if (fields.Count >= 4)
                    {
                        file += fields[1];
                        line += fields[2];
                        column += fields[3];
                        segments.Add(new Segment(jsLine, jsColumn, true, sources[file], line + 1, column));
                    }
                    else
                    {
                        segments.Add(new Segment(jsLine, jsColumn, false, null, 0, 0));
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
