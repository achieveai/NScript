//-----------------------------------------------------------------------
// <copyright file="EnumBoxTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;
    using System.Runtime.CompilerServices;

    /// <summary>
    /// Boxing an [Extended] enum builds valid JS and unboxes to its value (N26). Expected values are .NET 8's.
    /// </summary>
    public static class EnumBoxTests
    {
        [Extended]
        public enum Ext { A = 1, B = 2 }

        public enum Plain { Zero, One }

        public static void Main()
        {
            Ext x = Ext.B;
            Plain p = Plain.One;
            object ox = x, op = p;
            Console.WriteLine("unbox " + (int)(Ext)ox + " " + (int)(Plain)op);
            Console.WriteLine("round trip " + ((Ext)ox == Ext.B ? "y" : "n") + ((Plain)op == Plain.One ? "y" : "n"));
            object[] all = { Ext.A, x, p };
            Console.WriteLine("array " + (int)(Ext)all[0] + (int)(Ext)all[1] + (int)(Plain)all[2]);
        }
    }
}
