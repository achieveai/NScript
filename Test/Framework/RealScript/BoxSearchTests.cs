//-----------------------------------------------------------------------
// <copyright file="BoxSearchTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;
    using System.Collections;

    /// <summary>
    /// Array and list searches, GetValue / SetValue bounds, `as T?` and object.Equals on boxes (#179).
    /// Expected output is .NET 8's, with the .NET Array.IndexOf / SetValue(value, index) calls in place
    /// of NScript's instance IndexOf and SetValue(value, index).
    /// </summary>
    public static class BoxSearchTests
    {
        public enum Shade { Zero, One }

        public static void Main()
        {
            int[] arr = { 1, 2, 3 };
            Array a = arr;
            Console.WriteLine("indexof start " + T(() => a.IndexOf(1, -1)) + " " + T(() => a.IndexOf(1, 0)) + " " + T(() => a.IndexOf(3, 2)) + " " + T(() => a.IndexOf(1, 3)) + " " + T(() => a.IndexOf(1, 4)));
            Console.WriteLine("getvalue " + T(() => a.GetValue(2)) + " " + T(() => a.GetValue(3)) + " " + T(() => a.GetValue(-1)));
            Console.WriteLine("setvalue " + T(() => { a.SetValue(1, -1); return "set"; }) + " " + T(() => { a.SetValue(1, 3); return "set"; }) + " " + T(() => { a.SetValue("bad", 7); return "set"; }) + " " + T(() => { a.SetValue("bad", 0); return "set"; }) + " " + arr[0]);

            var enumerator = ((Array)new[] { 3 }).GetEnumerator();
            var seen = "";
            while (enumerator.MoveNext()) seen += enumerator.Current + ";";
            Console.WriteLine("enumerator " + seen + Y(enumerator.MoveNext()));

            object i1 = 1, c = Shade.One, s = "x", none = null;
            int? ai = i1 as int?, aw = c as int?, an = none as int?, asx = s as int?;
            Shade? ae = c as Shade?;
            Console.WriteLine("as nullable " + V(ai) + " " + V(ae) + " " + V(aw) + " " + V(an) + " " + V(asx));

            object b1 = 1, b2 = 1, b3 = 2, e1 = Shade.One, e2 = Shade.One, text = "t", other = new object();
            Console.WriteLine("equals " + Y(object.Equals(b1, b2)) + Y(object.Equals(e1, e2)) + Y(object.Equals(b1, b3)) + Y(object.Equals(b1, e1)) + Y(object.Equals(b1, none)) + Y(object.Equals(none, none)) + Y(object.Equals(text, "t")) + Y(object.Equals(other, new object())));

            var list = new System.Collections.Generic.List<object>();
            list.Add(1);
            list.Add(Shade.One);
            list.Add("s");
            list.Add(null);
            object one = 1, oneShade = Shade.One, two = 2;
            Console.WriteLine("list " + list.IndexOf(one) + list.IndexOf(oneShade) + list.IndexOf("s") + list.IndexOf(null) + list.IndexOf(two) + Y(list.Contains(one)) + Y(list.Contains(two)));
            IList ilist = list;
            Console.WriteLine("ilist " + ilist.IndexOf(one) + ilist.IndexOf(null) + Y(ilist.Contains(oneShade)) + Y(ilist.Contains(two)));
            ilist.Remove(oneShade);
            Console.WriteLine("remove " + Y(list.Remove(one)) + list.Count + list.IndexOf("s"));

            var ints = new System.Collections.Generic.List<int>();
            ints.Add(4);
            ints.Add(5);
            IList intList = ints;
            Console.WriteLine("int list " + ints.IndexOf(5) + intList.IndexOf(5) + intList.IndexOf(null) + intList.IndexOf("5") + Y(intList.Contains(4)));
        }

        private static string T(Func<object> f)
        {
            try
            {
                return "" + f();
            }
            catch (IndexOutOfRangeException)
            {
                return "IndexOutOfRange";
            }
            catch (ArgumentOutOfRangeException)
            {
                return "ArgumentOutOfRange";
            }
            catch (InvalidCastException)
            {
                return "InvalidCast";
            }
            catch (Exception)
            {
                return "Exception";
            }
        }

        private static string Y(bool b) => b ? "y" : "n";

        private static string V(int? v) => v.HasValue ? v.Value.ToString() : "null";

        private static string V(Shade? v) => v.HasValue ? ((int)v.Value).ToString() : "null";
    }
}
