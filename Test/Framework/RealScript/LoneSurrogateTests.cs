//-----------------------------------------------------------------------
// <copyright file="LoneSurrogateTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;

    /// <summary>
    /// A lone surrogate in a string literal keeps its UTF-16 code unit (#173). Stage 1 stores
    /// strings as UTF-8, and the script file is UTF-8: both turned the unit into U+FFFD.
    /// </summary>
    public static class LoneSurrogateTests
    {
        private const string LowConst = "\uDC00";

        public static void Main()
        {
            var lone = "\uD83D";
            Console.WriteLine("high " + (int)lone[0] + " " + lone.Length);

            var low = "a\uDE00b";
            Console.WriteLine("low " + (int)low[1] + " " + low.Length);

            var pair = "\uD83D\uDE00";
            Console.WriteLine("pair " + (int)pair[0] + " " + (int)pair[1] + " " + pair.Length);

            Console.WriteLine("const " + (int)LowConst[0]);
            Console.WriteLine("reversed " + (int)"\uDE00\uD83D"[0] + " " + (int)"\uDE00\uD83D"[1]);
            Console.WriteLine("switch " + Match(lone));
        }

        private static string Match(string text)
        {
            switch (text)
            {
                case "\uD83D":
                    return "high";
                case "\uFFFD":
                    return "replacement";
                default:
                    return "none";
            }
        }
    }
}
