//-----------------------------------------------------------------------
// <copyright file="ArrayInstanceTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// The instance members of an array (O6, O9) and the default of an enum array (O10). Expected
    /// output is from .NET 8, where the members NScript has on Array are static or extension methods.
    /// </summary>
    public static class ArrayInstanceTests
    {
        private enum Shade
        {
            Light,
            Dark,
        }

        public static void Main()
        {
            string[] words = { "a", "b", "c", "b" };
            int[] numbers = { 3, 1, 2 };
            Array untyped = numbers;
            Console.WriteLine("index " + words.IndexOf("b") + " " + words.IndexOf("b", 2) + " " + numbers.IndexOf(2) + " " + words.IndexOf("z"));
            Console.WriteLine("contains " + (words.Contains("c") ? "y" : "n") + (words.Contains("z") ? "y" : "n"));
            var copy = (int[])numbers.Clone();
            copy[0] = 9;
            Console.WriteLine("clone " + Join(numbers) + " " + Join(copy));
            copy.Reverse();
            Console.WriteLine("reverse " + Join(copy));
            var letters = (string[])words.Clone();
            letters.SetValue("x", 1);
            Console.WriteLine("values " + numbers.GetValue(1) + " " + letters[1] + " " + words[1]);
            // SetValue takes the value, then the index, as .NET does (#216).
            var slots = new int[3];
            slots.SetValue(2, 1);
            Console.WriteLine("setvalue " + Join(slots));
            Console.WriteLine("untyped " + untyped.IndexOf(1) + " " + untyped.Length + " " + ((int[])untyped.Clone()).Length);

            // CopyTo(Array, index) starts writing at index (#225, #237). Key order is not fixed.
            var byName = new StringDictionary<int>();
            byName["a"] = 1;
            byName["b"] = 2;
            Array named = new object[3];
            byName.CopyTo(named, 1);
            Console.WriteLine("string copyto " + Slots(named, NamePair, "a=1", "b=2"));
            var byNumber = new NumberDictionary<int>();
            byNumber[3] = 30;
            byNumber[4] = 40;
            Array numbered = new object[3];
            byNumber.CopyTo(numbered, 1);
            Console.WriteLine("number copyto " + Slots(numbered, NumberPair, "3=30", "4=40"));

            var shades = new Shade[2];
            Console.WriteLine("enum array " + (int)shades[0] + (int)shades[1] + " " + (shades[0] == Shade.Light ? "light" : "other"));
            Console.WriteLine("enum default " + (int)Make<Shade>(1)[0] + " " + (int)Default<Shade>());
        }

        private static T[] Make<T>(int length) => new T[length];

        private static T Default<T>() => default(T);

        private static string Slots(Array target, Func<object, string> pair, string first, string second)
        {
            string one = pair(target.GetValue(1)), two = pair(target.GetValue(2));
            var both = (one == first && two == second) || (one == second && two == first) ? first + " " + second : one + " " + two;
            return (target.GetValue(0) == null ? "null" : pair(target.GetValue(0))) + " " + both;
        }

        private static string NamePair(object slot) =>
            slot == null ? "null" : ((KeyValuePair<string, int>)slot).Key + "=" + ((KeyValuePair<string, int>)slot).Value;

        private static string NumberPair(object slot) =>
            slot == null ? "null" : (int)((KeyValuePair<Number, int>)slot).Key + "=" + ((KeyValuePair<Number, int>)slot).Value;

        private static string Join(int[] values)
        {
            var text = "";
            foreach (var value in values)
            {
                text += value + ",";
            }

            return text;
        }
    }
}
