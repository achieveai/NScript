//-----------------------------------------------------------------------
// <copyright file="EqualityComparerExecutionTests.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace RealScript
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;

    /// <summary>
    /// EqualityComparer&lt;T&gt;.Default, which the members of a record call for each field.
    /// Expected output is .NET 8's. Hash codes themselves are not printed: .NET does not specify them.
    /// </summary>
    public static class EqualityComparerExecutionTests
    {
        public enum Shade { Zero, One, Two }

        public class Plain
        {
            public int Value;
        }

        public class Money
        {
            private readonly int cents;

            public Money(int cents) { this.cents = cents; }

            public override bool Equals(object obj) => obj is Money other && other.cents == this.cents;

            // Leaves the range of an int when it is not wrapped.
            public override int GetHashCode() => unchecked((this.cents + 7) * 1521134295);
        }

        public class Coin : Money
        {
            public Coin(int cents) : base(cents) { }
        }

        public struct Size
        {
            public int Width;

            public Size(int width) { this.Width = width; }

            public override bool Equals(object obj) => obj is Size other && other.Width == this.Width;

            public override int GetHashCode() => this.Width;
        }

        // Three types .NET compares by value and NScript by reference (docs/language/limitations.md).
        public struct PlainSize
        {
            public int Width;
        }

        // Compares the last digit.
        public class LastDigit : EqualityComparer<int?>
        {
            public override bool Equals(int? x, int? y) => this.GetHashCode(x) == this.GetHashCode(y);

            public override int GetHashCode(int? obj) => obj.HasValue ? obj.Value % 10 : -1;
        }

        public class OwnDecimal : EqualityComparer<decimal>
        {
            public override bool Equals(decimal x, decimal y) => x == y;

            public override int GetHashCode(decimal obj) => EqualityComparer<decimal>.Default.GetHashCode(obj);
        }

        public class OwnNullableDecimal : EqualityComparer<decimal?>
        {
            public override bool Equals(decimal? x, decimal? y) => x.HasValue ? y.HasValue && x.Value == y.Value : !y.HasValue;

            public override int GetHashCode(decimal? obj) => obj.HasValue ? EqualityComparer<decimal>.Default.GetHashCode(obj.Value) : -1;
        }

        public class OnlyEquatable : IEquatable<OnlyEquatable>
        {
            public int Value;

            public bool Equals(OnlyEquatable other) => other != null && other.Value == this.Value;
        }

        public static void Main()
        {
            DefaultIsCachedPerType();
            NullsAreEqualOnlyToNull();
            StringsAreEqualByValue();
            NumbersAreEqualByValue();
            BoolsCharsAndEnumsAreEqualByValue();
            NullablesAreEqualByValue();
            ObjectsUseTheirOverride();
            ObjectsWithoutAnOverrideAreEqualByReference();
            TypesAreEqualToThemselves();
            StructsUseTheirOverride();
            ValuesHeldAsObjectKeepTheirType();
            DefaultWorksThroughItsInterfaces();
            HashCodesAreInt32();
            DatesAreEqualByInstant();
            AnInvalidDateEqualsItself();
            DecimalsAreEqualByValue();
            CombinedDelegatesAreEqualByCallbacks();
            AMissingNullableIsNull();
            NullablesComeBoxedThroughTheUntypedInterface();
            DecimalsComeBoxedThroughTheUntypedInterface();
            AMissingValueIsNullThroughBothInterfaces();
            AStringWrapperIsItsText();
            ARawNaNEqualsItself();
            PlainStructsTuplesAndIEquatableAreEqualByReference();
        }

        private static void DefaultIsCachedPerType()
        {
            object ints = EqualityComparer<int>.Default, strings = EqualityComparer<string>.Default;
            Console.WriteLine("cached " + Y(ints != null) + Y(ReferenceEquals(ints, EqualityComparer<int>.Default))
                + Y(ReferenceEquals(strings, EqualityComparer<string>.Default)) + Y(ReferenceEquals(ints, strings)));
        }

        private static void NullsAreEqualOnlyToNull()
        {
            Console.WriteLine("null string " + Pair<string>(null, null) + Pair<string>(null, "") + Pair<string>("a", null));
            Console.WriteLine("null object " + Pair<object>(null, null) + Pair<object>(null, new Plain()) + Pair<object>(0, null));
            Console.WriteLine("null override " + Pair<Money>(null, null) + Pair<Money>(null, new Money(1)) + Pair<Money>(new Money(1), null));
            Console.WriteLine("null hash " + EqualityComparer<string>.Default.GetHashCode(null) + EqualityComparer<object>.Default.GetHashCode(null)
                + EqualityComparer<Money>.Default.GetHashCode(null) + EqualityComparer<int?>.Default.GetHashCode(null));
        }

        private static void StringsAreEqualByValue()
        {
            string built = "a";
            built += "b";
            Console.WriteLine("string " + Pair("ab", built) + Pair("ab", "ba") + Pair("ab", "AB") + Pair("", "") + Pair("1", "01"));
            Console.WriteLine("string hash " + Differ("ab", "ba") + Differ("Ada", "Bob") + Differ("a", "aa") + Differ("a long text, item 1", "a long text, item 2"));
        }

        private static void NumbersAreEqualByValue()
        {
            Console.WriteLine("int " + Pair(3, 3) + Pair(3, 4) + Pair(0, 0) + Pair(-1, 1));
            Console.WriteLine("double " + Pair(1.5, 1.5) + Pair(1.5, 1.25) + Pair(double.NaN, double.NaN) + Pair(double.NaN, 0) + Pair(0.0, NegativeZero()));
            Console.WriteLine("long " + Pair(5000000000L, 5000000000L) + Pair(5000000000L, 705032704L));
            Console.WriteLine("number hash " + Differ(3, 4) + Differ(1.5, 1.25) + Differ(0.1, 0.2) + Differ(5000000000L, 5000000001L) + Differ(5000000000L, 705032704L));
        }

        private static void BoolsCharsAndEnumsAreEqualByValue()
        {
            Console.WriteLine("bool " + Pair(true, true) + Pair(false, false) + Pair(true, false) + " " + Differ(true, false));
            Console.WriteLine("char " + Pair('a', 'a') + Pair('a', 'b') + " " + Differ('a', 'b'));
            Console.WriteLine("enum " + Pair(Shade.One, Shade.One) + Pair(Shade.Zero, Shade.Zero) + Pair(Shade.One, Shade.Two) + " " + Differ(Shade.One, Shade.Two));
        }

        private static void NullablesAreEqualByValue()
        {
            Console.WriteLine("nullable int " + Pair<int?>(null, null) + Pair<int?>(null, 0) + Pair<int?>(0, null) + Pair<int?>(2, 2) + Pair<int?>(2, 3));
            Console.WriteLine("nullable bool " + Pair<bool?>(false, null) + Pair<bool?>(false, false));
            Console.WriteLine("nullable enum " + Pair<Shade?>(Shade.Zero, null) + Pair<Shade?>(Shade.Two, Shade.Two));
            Console.WriteLine("nullable struct " + Pair<Size?>(null, null) + Pair<Size?>(new Size(1), null) + Pair<Size?>(new Size(1), new Size(1)) + Pair<Size?>(new Size(1), new Size(2)));
        }

        private static void ObjectsUseTheirOverride()
        {
            Console.WriteLine("override " + Pair(new Money(5), new Money(5)) + Pair(new Money(5), new Money(6)));
            Console.WriteLine("override as object " + Pair<object>(new Money(5), new Money(5)) + Pair<object>(new Money(5), new Money(6)) + Pair<object>(new Money(5), "5"));
            Console.WriteLine("override in base " + Pair<Money>(new Coin(5), new Coin(5)) + Pair(new Coin(5), new Coin(6)));
            Console.WriteLine("override hash " + Differ(new Money(5), new Money(6)));
        }

        private static void ObjectsWithoutAnOverrideAreEqualByReference()
        {
            Plain p = new Plain { Value = 1 };
            int[] array = { 1 };
            Action action = DefaultIsCachedPerType;
            Console.WriteLine("reference " + Pair(p, p) + Pair(p, new Plain { Value = 1 }) + Pair(array, array) + Pair(array, new[] { 1 }) + Pair(action, action));
        }

        // The GetHashCode of a record hashes its own type, which is a JS function here.
        private static void TypesAreEqualToThemselves()
        {
            Console.WriteLine("type " + Pair(typeof(Money), typeof(Money)) + Pair(typeof(Money), typeof(Plain)) + Pair(typeof(int), typeof(string)) + Pair(typeof(Money), null)
                + Pair<object>(typeof(Money), typeof(Money)) + IsInt32(typeof(Money)));
        }

        private static void StructsUseTheirOverride()
        {
            Console.WriteLine("struct " + Pair(new Size(1), new Size(1)) + Pair(new Size(1), new Size(2)) + " " + Differ(new Size(1), new Size(2)));
        }

        private static void ValuesHeldAsObjectKeepTheirType()
        {
            Console.WriteLine("boxed " + Pair<object>(1, 1) + Pair<object>(1, 2) + Pair<object>(1, Shade.One) + Pair<object>(1, true) + Pair<object>("1", 1) + Pair<object>("ab", "ab"));
            Console.WriteLine("boxed struct " + Pair<object>(new Size(1), new Size(1)) + Pair<object>(new Size(1), new Size(2)));
            Console.WriteLine("boxed hash " + Differ<object>(1, 2) + Differ<object>(1.5, 1.25) + Differ<object>("ab", "ba"));
        }

        private static void DefaultWorksThroughItsInterfaces()
        {
            IEqualityComparer<string> typed = EqualityComparer<string>.Default;
            System.Collections.IEqualityComparer untyped = EqualityComparer<int>.Default;
            object one = 1, sameOne = 1, two = 2;
            Console.WriteLine("interface " + Y(typed.Equals("a", "a")) + Y(typed.Equals("a", "b")) + Y(typed.GetHashCode("a") == typed.GetHashCode("a")));
            Console.WriteLine("untyped " + Y(untyped.Equals(one, sameOne)) + Y(untyped.Equals(one, two)) + Y(untyped.Equals(one, null))
                + Y(untyped.GetHashCode(one) == untyped.GetHashCode(sameOne)));
        }

        private static void HashCodesAreInt32()
        {
            Console.WriteLine("int32 " + IsInt32("a text that is long enough to leave the range of an int") + IsInt32(1e300) + IsInt32(-0.5) + IsInt32(double.NaN)
                + IsInt32(double.PositiveInfinity) + IsInt32(9000000000L) + IsInt32(4000000000u) + IsInt32(int.MinValue) + IsInt32(true) + IsInt32(Shade.Two)
                + IsInt32(new Money(5)) + IsInt32(new Plain()) + IsInt32<object>(1e300) + IsInt32<int?>(7));
        }

        private static void DatesAreEqualByInstant()
        {
            DateTime day = new DateTime(2020, 1, 1), sameDay = new DateTime(2020, 1, 1), nextDay = new DateTime(2020, 1, 2);
            Console.WriteLine("date " + Pair(day, sameDay) + Pair(day, nextDay) + Pair<object>(day, sameDay) + Pair<object>(day, "x")
                + Pair<DateTime?>(day, sameDay) + Pair<DateTime?>(day, null) + " " + Differ(day, nextDay) + IsInt32(day));

            DateTime ten = new DateTime(2020, 1, 1, 10, 0, 0), sameTen = new DateTime(2020, 1, 1, 10, 0, 0), eleven = new DateTime(2020, 1, 1, 11, 0, 0);
            Console.WriteLine("time " + Pair(ten, sameTen) + Pair(ten, eleven) + Pair(ten, day) + Y(ten.Equals(sameTen)) + Y(ten.Equals(eleven)) + " " + Differ(ten, eleven));
        }

        // JavaScript only: .NET has no invalid date.
        private static void AnInvalidDateEqualsItself()
        {
            DateTime invalid = InvalidDate();
            Console.WriteLine("invalid date " + (invalid.Equals(invalid) ? "y" : "n") + Pair(invalid, invalid) + Pair(invalid, InvalidDate()));
        }

        [Script("return new Date(NaN);")]
        private static extern DateTime InvalidDate();

        private static void DecimalsAreEqualByValue()
        {
            int n = 5;
            decimal five = RawDecimal(5), sameFive = RawDecimal(5), six = RawDecimal(6), half = RawDecimal(2.5);
            Console.WriteLine("decimal " + Pair(five, five) + Pair(five, sameFive) + Pair(five, six) + Pair(half, half) + Pair(five, half)
                + " " + Differ(five, six) + Differ(half, five) + IsInt32(half));
            Console.WriteLine("nullable decimal " + Pair<decimal?>(five, sameFive) + Pair<decimal?>(five, six) + Pair<decimal?>(five, null) + Pair<decimal?>(null, null));
            Console.WriteLine("boxed decimal " + Pair<object>(five, sameFive) + Pair<object>(five, six) + Pair<object>(five, n));
        }

        private static void CombinedDelegatesAreEqualByCallbacks()
        {
            Action first = DefaultIsCachedPerType, second = NumbersAreEqualByValue;
            Console.WriteLine("combined delegate " + Pair(first + second, first + second) + Pair(first + second, second + first) + Pair(first + second, first) + Pair(first, second)
                + Pair<object>(first + second, first + second));
        }

        private static void AMissingNullableIsNull()
        {
            Console.WriteLine("missing nullable " + Pair(Missing(), null) + Pair(Missing(), Missing()) + Pair(Missing(), 0));
        }

        private static void NullablesComeBoxedThroughTheUntypedInterface()
        {
            Console.WriteLine("untyped nullable " + Untyped<int?>(2, 2) + Untyped<int?>(2, 3) + Untyped<int?>(0, 0) + Untyped<int?>(0, null) + Untyped<int?>(null, null)
                + Untyped<double?>(1.5, 1.5) + Untyped<double?>(1.5, 1.25) + Untyped<bool?>(false, false) + Untyped<bool?>(false, null)
                + Untyped<Shade?>(Shade.Two, Shade.Two) + Untyped<Shade?>(Shade.One, Shade.Two) + Untyped<Size?>(new Size(1), new Size(1)) + Untyped<Size?>(new Size(1), new Size(2)));

            System.Collections.IEqualityComparer lastDigit = new LastDigit();
            object twelve = 12, two = 2, three = 3;
            Console.WriteLine("own nullable comparer " + Y(lastDigit.Equals(twelve, two)) + Y(lastDigit.Equals(twelve, three)) + Y(lastDigit.Equals(two, null)) + Y(lastDigit.Equals(two, "2")) + lastDigit.GetHashCode(twelve));
        }

        private static void DecimalsComeBoxedThroughTheUntypedInterface()
        {
            decimal half = RawDecimal(2.5), sameHalf = RawDecimal(2.5), quarter = RawDecimal(2.25);
            Console.WriteLine("untyped decimal " + Untyped(half, sameHalf) + Untyped(half, quarter) + Untyped<decimal?>(half, sameHalf) + Untyped<decimal?>(half, quarter) + Untyped<decimal?>(half, null)
                + " " + UntypedDiffer(half, quarter) + UntypedDiffer<decimal?>(half, quarter));

            object boxed = half;
            Console.WriteLine("unboxed decimal " + Y((decimal)boxed == half) + Y((decimal)boxed == quarter) + Y(((decimal?)boxed).HasValue) + Y(boxed is decimal value && value == half));
            Console.WriteLine("decimal as another type " + Cast(() => (int)boxed) + " " + Cast(() => (int?)boxed) + " " + Cast(() => (double)boxed) + " " + Y(boxed is int));

            var own = new OwnDecimal();
            var ownNullable = new OwnNullableDecimal();
            Console.WriteLine("own decimal comparer " + BothInterfaces(own, half, sameHalf) + BothInterfaces(own, half, quarter)
                + " " + BothInterfaces(ownNullable, half, sameHalf) + BothInterfaces(ownNullable, half, quarter) + BothInterfaces(ownNullable, half, null));
        }

        // JavaScript only, as the next two: .NET has no undefined.
        private static void AMissingValueIsNullThroughBothInterfaces()
        {
            Console.WriteLine("missing " + Missing<string>("a") + Missing<object>("a") + Missing<object>(0) + Missing<Money>(new Money(1)) + Missing<int?>(0) + Missing<int>(0));
        }

        private static string Missing<T>(object present)
        {
            object missing = MissingObject();
            System.Collections.IEqualityComparer untyped = EqualityComparer<T>.Default;
            bool agree = untyped.Equals(missing, null) && untyped.Equals(null, missing) && untyped.Equals(missing, missing)
                && untyped.GetHashCode(missing) == 0 && untyped.GetHashCode(null) == 0
                && !untyped.Equals(missing, present) && !untyped.Equals(present, missing);
            return Y(agree);
        }

        private static void AStringWrapperIsItsText()
        {
            object wrapped = Wrapped("ab"), sameWrapped = Wrapped("ab"), other = Wrapped("ba");
            Console.WriteLine("string wrapper " + Pair<object>(wrapped, "ab") + Pair<object>(wrapped, sameWrapped) + Pair<object>(wrapped, "ba") + Pair<object>(wrapped, other)
                + Pair<object>(Wrapped("1"), 1) + " " + Differ<object>(wrapped, other));

            object throwing = WrappedWithThrowingValueOf("ab");
            Console.WriteLine("string wrapper own valueOf " + Pair<object>(throwing, throwing) + Pair<object>(throwing, "ab") + Pair<object>(throwing, wrapped) + Pair<object>(throwing, other));
        }

        private static void ARawNaNEqualsItself()
        {
            float single = (float)double.NaN;
            Console.WriteLine("raw nan " + Pair<object>(RawNumber(double.NaN), RawNumber(double.NaN)) + Pair<object>(RawNumber(double.NaN), RawNumber(1.5)) + Pair<object>(RawNumber(1.5), RawNumber(1.5))
                + Pair<object>(double.NaN, double.NaN) + Pair<object>(double.NaN, single));
        }

        private static void PlainStructsTuplesAndIEquatableAreEqualByReference()
        {
            // .NET prints yyy, as it compares each by value.
            Console.WriteLine("by reference " + Pair(new PlainSize { Width = 1 }, new PlainSize { Width = 1 }) + Pair((1, "a"), (1, "a"))
                + Pair(new OnlyEquatable { Value = 1 }, new OnlyEquatable { Value = 1 }));

            PlainSize size = new PlainSize { Width = 1 };
            OnlyEquatable equatable = new OnlyEquatable { Value = 1 };
            var tuple = (1, "a");
            Console.WriteLine("same " + Pair(size, size) + Pair(tuple, tuple) + Pair(equatable, equatable));
        }

        [Script("return undefined;")]
        private static extern object MissingObject();

        [Script("return new String(text);")]
        private static extern object Wrapped(string text);

        [Script("var wrapper = new String(text); wrapper.valueOf = function () { throw 'valueOf ran'; }; return wrapper;")]
        private static extern object WrappedWithThrowingValueOf(string text);

        // A number that never became a box.
        [Script("return value;")]
        private static extern object RawNumber(double value);

        // Pair through IEqualityComparer, which takes boxes. ! also when its hash is not the typed one.
        private static string Untyped<T>(T x, T y)
        {
            System.Collections.IEqualityComparer untyped = EqualityComparer<T>.Default;
            object boxedX = x, boxedY = y;
            bool equal = untyped.Equals(boxedX, boxedY);
            if (untyped.Equals(boxedY, boxedX) != equal || (equal && untyped.GetHashCode(boxedX) != untyped.GetHashCode(boxedY))
                || untyped.GetHashCode(boxedX) != EqualityComparer<T>.Default.GetHashCode(x))
            {
                return "!";
            }

            return Y(equal);
        }

        private static string UntypedDiffer<T>(T x, T y)
        {
            System.Collections.IEqualityComparer untyped = EqualityComparer<T>.Default;
            return Y(untyped.GetHashCode(x) != untyped.GetHashCode(y));
        }

        private static string Cast(Func<object> cast)
        {
            try
            {
                return "got " + cast();
            }
            catch (InvalidCastException)
            {
                return "throws";
            }
        }

        // y or n for equal, then for different hashes. ! when IEqualityComparer, which takes boxes, does not agree.
        private static string BothInterfaces<T>(EqualityComparer<T> comparer, T x, T y)
        {
            System.Collections.IEqualityComparer untyped = comparer;
            object boxedX = x, boxedY = y;
            bool equal = comparer.Equals(x, y);
            if (untyped.Equals(boxedX, boxedY) != equal || untyped.Equals(boxedY, boxedX) != equal || untyped.GetHashCode(boxedX) != comparer.GetHashCode(x))
            {
                return "!";
            }

            return Y(equal) + Y(comparer.GetHashCode(x) != comparer.GetHashCode(y));
        }

        // A decimal as JSON gives it: converting an int to decimal throws in NScript.
        [Script("return value;")]
        private static extern decimal RawDecimal(double value);

        // An int? that JSON left out.
        [Script("return undefined;")]
        private static extern int? Missing();

        private static double NegativeZero()
        {
            double zero = 0;
            return -zero;
        }

        private static string Y(bool b) => b ? "y" : "n";

        // y or n for equal; ! when equal values have different hash codes, or the order matters.
        private static string Pair<T>(T x, T y)
        {
            var comparer = EqualityComparer<T>.Default;
            bool equal = comparer.Equals(x, y);
            if (comparer.Equals(y, x) != equal || (equal && comparer.GetHashCode(x) != comparer.GetHashCode(y)))
            {
                return "!";
            }

            return Y(equal);
        }

        private static string Differ<T>(T x, T y) => Y(EqualityComparer<T>.Default.GetHashCode(x) != EqualityComparer<T>.Default.GetHashCode(y));

        private static string IsInt32<T>(T value)
        {
            double hash = EqualityComparer<T>.Default.GetHashCode(value);
            return Y(hash >= -2147483648.0 && hash <= 2147483647.0 && hash % 1 == 0);
        }
    }
}
