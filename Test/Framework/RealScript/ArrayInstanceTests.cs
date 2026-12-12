//-----------------------------------------------------------------------
// <copyright file="ArrayInstanceTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;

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

            var shades = new Shade[2];
            Console.WriteLine("enum array " + (int)shades[0] + (int)shades[1] + " " + (shades[0] == Shade.Light ? "light" : "other"));
            Console.WriteLine("enum default " + (int)Make<Shade>(1)[0] + " " + (int)Default<Shade>());
        }

        private static T[] Make<T>(int length) => new T[length];

        private static T Default<T>() => default(T);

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
