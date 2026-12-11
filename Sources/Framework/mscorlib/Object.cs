namespace System
{
    using System.Collections;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;

    [IgnoreNamespace]
    [Extended]
    public class Object
    {
        /// <summary>
        /// Pointer to the type. This most of the time is __constructor__.
        /// </summary>
        [PreserveName]
        [IntrinsicField]
        internal readonly Type Constructor;

        /// <summary>
        /// The imported extension.
        /// This is really a store for extension fields on imported and JSONType types.
        /// </summary>
        internal object importedExtension;

        public extern Object();

        [MakeStaticUsage]
        [Script("return this.constructor;")]
        public extern Type GetType();

        [ScriptName("toLocaleString")]
        public extern virtual string ToLocaleString();

        [ScriptName("toString")]
        public extern virtual string ToString();

        // As .NET for a box: two equal boxes of one type are equal (#179). Other objects compare by
        // reference, even when they override Equals.
        [Script("return obj1 === obj2 || obj1 instanceof @{[mscorlib]System.ValueType} && @{[mscorlib]System.Object::BoxEquals([mscorlib]System.Object, [mscorlib]System.Object)}(obj1, obj2);")]
        [IgnoreGenericArguments]
        public extern static bool Equals<T>(T obj1, T obj2);

        private static bool BoxEquals(object box, object other)
        {
            return box.Equals(other);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        // A string held as an object reaches the virtual slot as a String wrapper (#179).
        [Script("return this === obj2 || this instanceof @:String && this.valueOf() === obj2;")]
        public extern virtual bool Equals(object obj2);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual int GetHashCode()
        {
            return 0;
        }

        [Script("return obj1 === obj2;")]
        public extern static bool ReferenceEquals(object obj1, object obj2);

        [Script("return obj === null || typeof obj == \"undefined\";")]
        [IgnoreGenericArguments]
        public extern static bool IsNullOrUndefined<T>(T obj);

        [Script("return {toJSON: @{[mscorlib]System.Object::NoReturn()}};")]
        private extern static object GetNewImportedExtension();

        [Script("return undefined;")]
        private extern static void NoReturn();
    }
}