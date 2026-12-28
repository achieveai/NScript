//-----------------------------------------------------------------------
// <copyright file="AssignmentValueTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace NScript.Converter.Test.JsExecutionTests
{
    using System;
    using System.IO;
    using System.Linq;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using Mono.Cecil;
    using NScript.CLR;
    using NScript.Csc.Lib.Test;

    /// <summary>
    /// #310 and #315: the value of a simple (or compound) assignment to a setter property
    /// or indexer is the assigned value, not the void setter's undefined return.
    /// </summary>
    [TestClass]
    public class AssignmentValueTests
    {
        [DataTestMethod]
        [TestCategory("CI")]
        [DataRow(true)]
        [DataRow(false)]
        public void SetterAndIndexerAssignmentsYieldAssignedValue(bool isDebug)
        {
            string script = GetScript(Source, isDebug);
            JsExecutionHelper.ExecuteScript(
                string.Join(
                    Environment.NewLine,
                    "simple 5 5",
                    "chain 7 7 7",
                    "indexer 9 11 11 11",
                    "refindex true true 42",
                    "strdict true true true 88 1",
                    "static 13 13",
                    "string new new",
                    "compound 13 15 6 6 14 14",
                    "order RV 20 20",
                    "indexorder RIV 21 21",
                    "once 50 1 50",
                    "array 8 8"),
                script);
        }

        private static string GetScript(string source, bool isDebug)
        {
            TestAssemblyLoader.LoadAssemblies();
            string folder = Path.Combine(
                TestResources.FixtureDirectory,
                "assignment-value-" + System.Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            File.Copy(
                Path.Combine(TestResources.FixtureDirectory, "mscorlib.dll"),
                Path.Combine(folder, "mscorlib.dll"));
            TestResources.CompileSource(folder, "AssignmentValueCase", source, isDebug, "mscorlib");

            using (var context = new ClrContext())
            {
                context.LoadAssembly(Path.Combine(folder, "mscorlib.dll"));
                context.LoadAssembly(Path.Combine(folder, "AssignmentValueCase.dll"));
                var entry = context.Modules
                    .Single(module => module.Assembly.Name.Name == "AssignmentValueCase")
                    .GetType("Program")
                    .Methods.Single(method => method.Name == "Main");

                string script = JsExecutionHelper.GetScript(context, entry, isDebug);
                return script;
            }
        }

        private const string Source = @"
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class Box
{
    private int p;
    public int P { get { return p; } set { p = value; } }
    private static int sp;
    public static int SP { get { return sp; } set { sp = value; } }
    private int[] data = new int[5];
    public int this[int i] { get { return data[i]; } set { data[i] = value; } }
    private string s = ""old"";
    public string S { get { return s; } set { s = value; } }
    private Box next;
    public Box Next { get { return next; } set { next = value; } }
}

public static class Program
{
    private static string log = """";
    private static int count = 0;
    private static Box sharedBox = new Box();

    [Script(""console.info(text);"")]
    private static extern void WriteLine(string text);

    private static Box GetBox() { log = log + ""R""; return sharedBox; }
    private static int Idx() { log = log + ""I""; return 3; }
    private static int NextVal() { log = log + ""V""; return 20; }
    private static int NextVal21() { log = log + ""V""; return 21; }
    private static int CountValue() { count++; return 50; }

    public static void Main()
    {
        var b = new Box();
        int a = b.P = 5;
        WriteLine(""simple "" + a + "" "" + b.P);

        var b2 = new Box();
        int chainVal = (b.P = b2.P = 7);
        WriteLine(""chain "" + b.P + "" "" + b2.P + "" "" + chainVal);

        int c = b[2] = 9;
        int chainIdx = (b[1] = b[2] = 11);
        WriteLine(""indexer "" + c + "" "" + b[2] + "" "" + chainIdx + "" "" + b[1]);

        Box holder = new Box();
        Box item = new Box();
        item.P = 42;
        Box x = holder.Next = item;
        WriteLine(""refindex "" + Object.ReferenceEquals(x, holder.Next) + "" "" + Object.ReferenceEquals(x, item) + "" "" + holder.Next.P);

        var sd = new StringDictionary<Box>();
        Box sb1 = new Box(); sb1.P = 77;
        Box sb2 = new Box(); sb2.P = 88;
        Box sr1 = (sd[""slot""] = sb1);
        Box sr2 = (sd[""slot""] = sb2);
        WriteLine(""strdict "" + Object.ReferenceEquals(sr1, sb1) + "" "" + Object.ReferenceEquals(sr2, sb2) + "" "" + Object.ReferenceEquals(sd[""slot""], sb2) + "" "" + sd[""slot""].P + "" "" + sd.Count);

        int s = Box.SP = 13;
        Box.SP = Box.SP;
        Box.SP = 13;
        WriteLine(""static "" + s + "" "" + Box.SP);

        string str = b.S = ""new"";
        WriteLine(""string "" + str + "" "" + b.S);

        b.P = 10;
        int comp = (b.P += 3);
        b[0] = 2;
        int icomp = (b[0] += 4);
        b.P = 13;
        int inc = ++b.P;
        int post = b.P++;
        WriteLine(""compound "" + comp + "" "" + b.P + "" "" + icomp + "" "" + b[0] + "" "" + inc + "" "" + post);

        log = """";
        var r = GetBox().P = NextVal();
        WriteLine(""order "" + log + "" "" + r + "" "" + sharedBox.P);

        log = """";
        sharedBox.P = 99;
        var r2 = GetBox()[Idx()] = NextVal21();
        WriteLine(""indexorder "" + log + "" "" + r2 + "" "" + sharedBox[3]);

        var q = b.P = CountValue();
        WriteLine(""once "" + q + "" "" + count + "" "" + b.P);

        int[] arr = new int[3];
        int ar = arr[1] = 8;
        WriteLine(""array "" + ar + "" "" + arr[1]);
    }
}
";
    }
}
