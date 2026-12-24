//-----------------------------------------------------------------------
// <copyright file="EqualityComparer.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace System.Collections.Generic
{
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;

	/// <summary>Provides a base class for implementations of the <see cref="T:System.Collections.Generic.IEqualityComparer`1" /> generic interface.</summary>
	/// <typeparam name="T">The type of objects to compare.</typeparam>
	[EditorBrowsable(EditorBrowsableState.Never)]
	public abstract class EqualityComparer<T> : IEqualityComparer, IEqualityComparer<T>
	{
		private static EqualityComparer<T> defaultComparer;

		/// <summary>Returns a default equality comparer for the type specified by the generic argument.</summary>
		/// <returns>The default instance of the <see cref="T:System.Collections.Generic.EqualityComparer`1" /> class for type <paramref name="T" />.</returns>
		public static EqualityComparer<T> Default
		{
			get
			{
				return defaultComparer ?? (defaultComparer = new DefaultEqualityComparer<T>());
			}
		}

		/// <summary>When overridden in a derived class, determines whether two objects of type <paramref name="T" /> are equal.</summary>
		/// <returns>true if the specified objects are equal; otherwise, false.</returns>
		/// <param name="x">The first object to compare.</param>
		/// <param name="y">The second object to compare.</param>
		public abstract bool Equals(T x, T y);

		/// <summary>When overridden in a derived class, serves as a hash function for the specified object for hashing algorithms and data structures, such as a hash table.</summary>
		/// <returns>A hash code for the specified object.</returns>
		/// <param name="obj">The object for which to get a hash code.</param>
		/// <exception cref="T:System.ArgumentNullException">The type of <paramref name="obj" /> is a reference type and <paramref name="obj" /> is null.</exception>
		public abstract int GetHashCode(T obj);
		internal virtual int IndexOf(T[] array, T value, int startIndex, int count)
		{
			int num = startIndex + count;
			for (int i = startIndex; i < num; i++)
			{
				if (this.Equals(array[i], value))
				{
					return i;
				}
			}
			return -1;
		}
		internal virtual int LastIndexOf(T[] array, T value, int startIndex, int count)
		{
			int num = startIndex - count + 1;
			for (int i = startIndex; i >= num; i--)
			{
				if (this.Equals(array[i], value))
				{
					return i;
				}
			}
			return -1;
		}
		/// <summary>Returns a hash code for the specified object.</summary>
		/// <returns>A hash code for the specified object.</returns>
		/// <param name="obj">The <see cref="T:System.Object" /> for which a hash code is to be returned.</param>
		/// <exception cref="T:System.ArgumentNullException">The type of <paramref name="obj" /> is a reference type and <paramref name="obj" /> is null.-or-<paramref name="obj" /> is of a type that cannot be cast to type <paramref name="T" />.</exception>
		int IEqualityComparer.GetHashCode(object obj)
		{
			if (object.IsNullOrUndefined(obj))
			{
				return 0;
			}
			if (DefaultEquality.IsValueOf(typeof(T), obj))
			{
				return this.HashObject(obj);
			}

            throw new Exception("object is null");
		}
		/// <summary>Determines whether the specified objects are equal.</summary>
		/// <returns>true if the specified objects are equal; otherwise, false.</returns>
		/// <param name="x">The first object to compare.</param>
		/// <param name="y">The second object to compare.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="x" /> or <paramref name="y" /> is of a type that cannot be cast to type <paramref name="T" />.</exception>
		bool IEqualityComparer.Equals(object x, object y)
		{
			if (x == y)
			{
				return true;
			}
			if (object.IsNullOrUndefined(x) || object.IsNullOrUndefined(y))
			{
				return object.IsNullOrUndefined(x) && object.IsNullOrUndefined(y);
			}
			if (DefaultEquality.IsValueOf(typeof(T), x) && DefaultEquality.IsValueOf(typeof(T), y))
			{
				return this.EqualObjects(x, y);
			}
			return false;
		}

		internal virtual bool EqualObjects(object x, object y)
		{
			return this.Equals((T)x, (T)y);
		}

		internal virtual int HashObject(object obj)
		{
			return this.GetHashCode((T)obj);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.EqualityComparer`1" /> class.</summary>
		protected EqualityComparer()
		{
		}
	}

	/// <summary>
	/// Compares with the Equals and GetHashCode of the value. A value type is boxed as T first, as its
	/// raw JavaScript value has no type.
	/// </summary>
	internal sealed class DefaultEqualityComparer<T> : EqualityComparer<T>
	{
		public override bool Equals(T x, T y)
		{
			return DefaultEquality.AreEqual(x, y);
		}

		public override int GetHashCode(T obj)
		{
			return DefaultEquality.Hash(obj);
		}

		// The boxes are compared as they are: unboxing a decimal loses its value.
		internal override bool EqualObjects(object x, object y)
		{
			return DefaultEquality.AreEqual(DefaultEquality.BoxRaw(typeof(T), x), DefaultEquality.BoxRaw(typeof(T), y));
		}

		internal override int HashObject(object obj)
		{
			return DefaultEquality.Hash(DefaultEquality.BoxRaw(typeof(T), obj));
		}
	}

	internal static class DefaultEquality
	{
		// Whether obj, which is not null, is a T. A T? that has a value is boxed as its T.
		[Script(@"return (type.@{[mscorlib]System.Type::IsNullable} ? type.@{[mscorlib]System.Type::genericParameters}[0] : type)
				.@{[mscorlib]System.Type::IsInstanceOfType([mscorlib]System.Object)}(obj);")]
		internal static extern bool IsValueOf(Type type, object obj);

		// A raw value, as JSON gives, boxed as type so that it equals a box of the same value.
		[Script(@"return typeof obj === ""object"" ? obj
				: @{[mscorlib]System.Type::BoxTypeInstance([mscorlib]System.Type, [mscorlib]System.Object)}(type, obj);")]
		internal static extern object BoxRaw(Type type, object obj);

		internal static bool AreEqual(object x, object y)
		{
			if (object.IsNullOrUndefined(x) || object.IsNullOrUndefined(y))
			{
				return object.IsNullOrUndefined(x) && object.IsNullOrUndefined(y);
			}

			x = Text(x);
			y = Text(y);
			return object.ReferenceEquals(x, y) || x.Equals(y) || (IsNaN(x) && IsNaN(y) && x.GetType() == y.GetType())
				|| AreEqualNatives(x, y);
		}

		internal static int Hash(object obj)
		{
			return object.IsNullOrUndefined(obj) ? 0 : HashValue(obj);
		}

		// Two values whose type is a native JavaScript one and has no Equals of its own: boxed decimals,
		// which are Number objects and not ValueType boxes, and combined delegates.
		[Script(@"return x instanceof @:Number && y instanceof @:Number ? x.valueOf() === y.valueOf()
				: typeof x === ""function"" && typeof y === ""function""
					&& @{[mscorlib]System.Delegate::op_Equality([mscorlib]System.Delegate, [mscorlib]System.Delegate)}(x, y);")]
		private static extern bool AreEqualNatives(object x, object y);

		// JavaScript library code can give a string as a String object.
		[Script(@"return obj instanceof @:String ? obj.valueOf() : obj;")]
		private static extern object Text(object obj);

		// NaN equals NaN in .NET's Equals, but not in JavaScript's ===, which a box compares with.
		[Script(@"var value = typeof box === ""number"" ? box : box.@{[mscorlib]System.ValueType::boxedValue};
			return typeof value === ""number"" && value !== value;")]
		private static extern bool IsNaN(object box);

		// Strings and numbers are hashed here: String has no GetHashCode of its own, and that of a box
		// drops the fraction. An override may return a number outside int, as int arithmetic does not
		// wrap in JavaScript, so its result is made an int.
		[Script(@"
			var value = obj instanceof @{[mscorlib]System.ValueType} ? obj.@{[mscorlib]System.ValueType::boxedValue}
				: obj instanceof @:Number || obj instanceof @:String ? obj.valueOf() : obj;
			var hash = 0, i;
			if (typeof value === ""number"") {
				if (value === (value | 0))
					return value | 0;
				value = """" + value;
			}
			if (typeof value !== ""string"")
				return @{[mscorlib]System.Collections.Generic.DefaultEquality::OwnHash([mscorlib]System.Object)}(obj) | 0;
			for (i = 0; i < value.length; i++)
				hash = hash * 31 + value.charCodeAt(i) | 0;
			return hash;")]
		private static extern int HashValue(object obj);

		private static int OwnHash(object obj)
		{
			return obj.GetHashCode();
		}
	}
}
