//-----------------------------------------------------------------------
// <copyright file="ForIteratorTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;

    /// <summary>
    /// A `for` whose condition declares a variable (#179): its iterator runs in the run the variable
    /// belongs to, also after `continue`. Expected output is from .NET 8.
    /// </summary>
    public static class ForIteratorTests
    {
        private static System.Collections.Generic.List<Func<int>> fs = new System.Collections.Generic.List<Func<int>>();

        public static void Main()
        {
            // By design NScript differs from .NET here (docs/language/limitations.md): a `continue`
            // inside a try runs the iterator before the finally. .NET prints "bfi1fi2bfi3".
            int st = 0;
            var log = "";
            for (; Step(ref st, out var v); log += "i" + v) { try { if (v == 2) continue; log += "b"; } finally { log += "f"; } }
            Console.WriteLine("continue in try with finally " + log);

            // An iterator whose conversion needs temporaries (`?.`, `??`) beside an element compound
            // assignment. The index has no side effect: `a[i++] += x` evaluates i++ twice (a separate bug).
            st = 0;
            var arr = new int[3];
            int at = 0;
            var node = new Node { V = 1, Next = new Node { V = 2 } };
            log = "";
            for (; Step(ref st, out var v); arr[at % 3] += v * 10, at++, log += (node?.V ?? -1) + ",", node = node?.Next, fs.Add(() => v)) { if (v == 2) continue; }
            Console.WriteLine("iterator with temporaries " + arr[0] + "," + arr[1] + "," + arr[2] + " " + log + " " + at);
            Check("iterator with temporaries, lambdas");

            st = 0;
            for (; Step(ref st, out var v); fs.Add(() => v)) { }
            Check("lambda in iterator");

            st = 0;
            for (; Step(ref st, out var v); fs.Add(() => v)) { if (v == 2) continue; }
            Check("lambda in iterator, continue in if");

            st = 0;
            for (; Step(ref st, out var v); fs.Add(() => v)) { continue; }
            Check("lambda in iterator, plain continue");

            st = 0;
            for (; Step(ref st, out var v); fs.Add(() => v)) { switch (v) { case 2: continue; default: fs.Add(() => -v); break; } }
            Check("continue in switch");

            st = 0;
            for (; Step(ref st, out var v); v++) fs.Add(() => v);
            Check("iterator writes the variable");

            st = 0;
            for (; Step(ref st, out var v); v += 10) { fs.Add(() => v); if (v == 2) continue; v += 100; }
            Check("iterator writes the variable, continue");

            st = 0;
            int its = 0;
            for (; Step(ref st, out var v); its++) { foreach (var x in A()) { if (x == 2) continue; fs.Add(() => v * 10 + x); } }
            fs.Add(() => its);
            Check("continue in nested foreach");

            st = 0;
            its = 0;
            for (; Step(ref st, out var v); its++) { int k = 0; while (k < 3) { k++; if (k == 2) continue; } do { k--; if (k == 1) continue; } while (k > 0); for (int i = 0; i < 2; i++) { continue; } }
            fs.Add(() => its);
            Check("continue in nested while, do, for");

            st = 0;
            its = 0;
            for (; Step(ref st, out var v); its++, fs.Add(() => v)) { int st2 = 0; for (; Step(ref st2, out var u); fs.Add(() => v * 10 + u)) { if (u == 2) continue; } }
            fs.Add(() => its);
            Check("continue in nested run-scoped for");

            st = 0;
            its = 0;
            for (; Step(ref st, out var v); its++) { Action a = () => { for (int i = 0; i < 3; i++) { if (i == 1) continue; its += 10; } }; a(); }
            fs.Add(() => its);
            Check("continue in lambda");

            st = 0;
            its = 0;
            for (; Step(ref st, out var v); its++) { void L() { foreach (var x in A()) { if (x == 1) continue; its += 10; } } L(); }
            fs.Add(() => its);
            Check("continue in local function");

            st = 0;
            its = 0;
            for (; Step(ref st, out var v); its++, fs.Add(() => v)) { if (v == 2) break; }
            fs.Add(() => its);
            Check("break skips the iterator");

            st = 0;
            its = 0;
            for (; Step(ref st, out var v); its++, fs.Add(() => v * 10 + its)) { if (v == 1) continue; }
            Check("two iterator expressions");

            st = 0;
            for (int i = 0; i < 5 && Step(ref st, out var v); i++, fs.Add(() => v * 10 + i)) { if (v == 2) continue; }
            Check("initializer and condition variable");

            st = 0;
            for (; Step(ref st, out var v); fs.Add(() => v)) { try { if (v == 2) throw new Exception("e"); } catch (Exception) { continue; } fs.Add(() => -v); }
            Check("continue in catch");
        }

        private static void Check(string name)
        {
            var s = "";
            for (int k = 0; k < fs.Count; k++)
            {
                s += fs[k]() + ",";
            }

            fs = new System.Collections.Generic.List<Func<int>>();
            Console.WriteLine(name + " " + s);
        }

        private static int[] A() => new int[] { 1, 2, 3 };

        private static bool Step(ref int k, out int v) { v = ++k; return k <= 3; }

        private class Node
        {
            public int V;

            public Node Next;
        }
    }
}
