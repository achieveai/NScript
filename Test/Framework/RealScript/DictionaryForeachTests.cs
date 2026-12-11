//-----------------------------------------------------------------------
// <copyright file="DictionaryForeachTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;
    using System.Collections;

    /// <summary>
    /// foreach over the non-generic Dictionary (a JS object): each run has its own entry (N21).
    /// </summary>
    public static class DictionaryForeachTests
    {
        public static void Main()
        {
            // A virtual Equals call writes a slot onto Object.prototype; it is not an entry (#179).
            object any = new object();
            var empty = new Dictionary();
            var count = 0;
            foreach (DictionaryEntry e in empty) count++;
            Console.WriteLine("empty " + count + (any.Equals(any) ? "" : "!"));

            var d = new Dictionary();
            d["a"] = 1;
            d["b"] = "two";
            var s = "";
            foreach (DictionaryEntry e in d) s += e.Key + "=" + e.Value + ";";
            Console.WriteLine("loop " + s);

            var fs = new System.Collections.Generic.List<Func<string>>();
            foreach (DictionaryEntry e in d) fs.Add(() => e.Key);
            Console.WriteLine("captured entry " + fs[0]() + fs[1]());

            fs = new System.Collections.Generic.List<Func<string>>();
            foreach (DictionaryEntry e in d) { var k = e.Key + "!"; fs.Add(() => k); }
            Console.WriteLine("captured body local " + fs[0]() + fs[1]());

            foreach (DictionaryEntry e in d) { if (e.Key == "a") continue; Console.WriteLine("continue " + e.Key); }

            Func<Dictionary, string> keys = x => { var r = ""; foreach (DictionaryEntry e in x) r += e.Key; return r; };
            Console.WriteLine("in lambda " + keys(d));
        }
    }
}
