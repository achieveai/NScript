# Framework Core — supported BCL surface

> **Audience:** *App authors*.

## TL;DR

NScript ships its own `mscorlib.dll` and `System.Core.dll` (under `Sources/Framework/mscorlib/` and `Sources/Framework/System.Core/`). These are *not* the official .NET BCL — they are a curated subset shaped for translation to JavaScript, with a few NScript-specific additions. This page summarises what is available, what behaves identically to .NET, and the well-known gotchas.

## Reference — what is in `mscorlib`

The full file list lives under `Sources/Framework/mscorlib/`. Highlights:

| Area | Types |
|---|---|
| Primitives & boxing | `Object`, `String`, `Boolean`, `Char`, `Byte`, `SByte`, `Int16`, `UInt16`, `Int32`, `UInt32`, `Int64`, `UInt64`, `Single`, `Double`, `Decimal`, `Number`, `Nullable<T>`, `ValueTuple` |
| Time | `DateTime`, `DateFormatInfo`, `NumberFormatInfo`, `CultureInfo` |
| Delegates / events | `Delegate`, `MulticastDelegate`, `Action`, `Action<...>` (up to 8 args), `Func<...>`, `EventHandler`, `EventArgs`, `EventBinder`, `EventTarget`, `ErrorEvent` (a DOM event, not an exception) |
| Collections | `Array`, `NativeArray`, `Collections.Generic.List<T>`, `StringDictionary<T>`, `NumberDictionary<T>` (constructing `Dictionary<TKey,TValue>` is a compile error), `IEnumerable<T>`, `IEnumerator<T>`, `HashSet<T>`, LINQ enumerable extensions in `System.Linq` |
| Exceptions | `Exception`, `ArgumentException`, `ArgumentNullException`, `ArgumentOutOfRangeException`, `InvalidOperationException`, `ObjectDisposedException`, `NotSupportedException`, `NotImplementedException`, `InvalidProgramException`, `IndexOutOfRangeException`, `FormatException`, `OverflowException`, `InvalidCastException`, `ArrayTypeMismatchException`, `NullReferenceException`, `KeyNotFoundException`, `TimeoutException`, `OperationCanceledException`, `DivideByZeroException`, `EventBasedException` |
| Numeric constants | `int.MaxValue` / `MinValue`, `uint.MaxValue`, `long.MaxValue` / `MinValue`, `short.MaxValue`, `byte.MaxValue`, `char.MaxValue`, `float.MaxValue`, `double.MaxValue` / `MinValue` / `Epsilon` / `NaN` / `PositiveInfinity` / `NegativeInfinity` |
| Async | `Threading.Tasks.Task`, `Task<T>`, `IAsyncStateMachine`, `Promise`, async/await machinery in `Runtime.CompilerServices` |
| Strings | `StringBuilder`, `String.Format`, `RegularExpression`, `String.Replace` (`StringReplaceCallback`) |
| Math | `Math`, `Number` |
| Reflection (limited) | `Type`, `RuntimeFieldHandle`, `RuntimeTypeHandle`, `Activator` |
| Misc | `Guid`, `IntPtr`, `Environment`, `Diagnostics.Debug`, `Threading.Thread` (extremely limited — JS is single-threaded) |

`System.Core` adds extended LINQ and async streams scaffolding. `Microsoft.CSharp` adds the late-binding plumbing used by `dynamic` (see [interop/dynamic.md](../interop/dynamic.md)).

## Quick start

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

public static class CountVowels
{
    public static int Run(IEnumerable<string> words)
    {
        return words
            .SelectMany(w => w.ToCharArray())
            .Count(c => "aeiou".IndexOf(c) >= 0);
    }
}
```

This compiles cleanly: generics, LINQ, lambdas, and string indexing all work as in .NET.

## What works identically to .NET

- Generic types and methods, including constraints
- Lambdas and closures
- LINQ-to-objects (`Where`, `Select`, `OrderBy`, `GroupBy`, `Aggregate`, `ToList`, `ToArray`, `Distinct`, `First`/`Single`/etc.)
- `async` / `await` (Task-based, lowered into a state machine; see ADR 0006)
- Pattern matching (`is` patterns, switch expressions for C# 8 — see [csharp8-todos.md](../../csharp8-todos.md))
- Null-coalescing (`??`, `??=`)
- Range and index operators (`..`, `^`)
- `using` / `using var` for `IDisposable`
- Tuples and value tuples
- `String.Format`
- Interpolated strings, except as listed in [limitations](../language/limitations.md)

## Known gotchas

### `List<T>.RemoveAt(0)` is O(n)

`List<T>` is implemented over a JS native array. `RemoveAt(0)` lowers to `Array.splice(0, 1)`, which shifts every subsequent element. For high-frequency eviction (queue-like usage), prefer a small ring buffer or batch removal. Reference: WI-11 `HttpLogSink` redesign.

### Integer arithmetic is JS double semantics

All numeric primitives compile through JavaScript `Number` (IEEE-754 double). Beyond `2^53` you lose integer precision. `Int64` / `UInt64` use a polyfill but are still backed by doubles in many operations — do not assume bit-exact 64-bit semantics. `Decimal` is similarly non-faithful: it does not give .NET-style decimal arithmetic.

### BCL members that are not exact in JavaScript

| Member | In JavaScript |
|---|---|
| `long.MaxValue` | 2^63, one too high. `long.MaxValue - 1 == long.MaxValue`, and it prints `9223372036854776000`. The other numeric constants are exact. |
| `int.MaxValue` and the other limits | No wrap at run time: `i = int.MaxValue; i++` gives 2147483648. |
| `double.NaN` in a pattern or a `case` label | Build error CS0656: mscorlib has no `Double.IsNaN`. Use `x != x`. |
| `double.MaxValue.ToString()` | Lower-case `e`: `1.7976931348623157e+308`. A `float` prints as a double. |
| A `double` literal in the generated JS | Written with the invariant culture (`1.5`, `1E+21`), whatever the culture of the build machine. |
| A delegate as text | The JS name, not .NET's. From an instance method: `Type::method` (`Owner::run_d`); in an optimized bundle the type can be missing (`::d`). From a static method, a local function or a lambda: the JS function name. |
| `Array.Copy` | Checks its arguments, then the element types: `ArrayTypeMismatchException` before anything is written, `InvalidCastException` at the first element that does not fit (the ones before it are copied, as in .NET). It checks number and enum types, `object`, `Array`, and the non-generic classes, structs and interfaces of the bundle: a class goes into its base class or an interface it has, and back element by element; a number goes into a wider number type, or one of the same size and the other sign, keeping the bits as .NET does. Any other element type (a generic class or interface, an array type, an imported type such as `NativeArray`, a delegate, `Type`, `Number`, `decimal`) takes only itself, or, from a checked type such as `object`, an element whose prototype is its own; it goes as it is into `object[]`. Two exceptions: a closed generic struct is boxed into `object[]`, and a box of it is unboxed back into its own array (a box of another closed type does not fit); `Type[]` takes only a type the runtime knows, one with a `TypeId` (a static class has one only where `typeof` gives it, a closed generic one too), not a JS function, a lambda or a bound or multicast delegate. A generic class or interface, or an array type, also goes into an element type it converts to by reference, variance included, as in .NET: `List<string>[]` into `IEnumerable<object>[]`, `string[][]` into `object[][]` or `IList<object>[]`, `Circle[][]` into `Shape[][]` (#175). `System.Array` is the base of every array at run time (`ArrayImpl`, #175), so `Array[]` takes any array, not a native JS array, which `NativeArray[]` takes. A number copied into a `float[]` is rounded to single precision. Overlapping ranges, and overlapping views of one `ArrayBuffer`, keep the source values. Structs are copied by reference, as in every assignment. |
| `Array.Copy`, not as .NET | Copies .NET allows that throw: `int[][]` into `uint[][]`, `object[][]` into `string[][]`, `Element[]` into `Node[]` (all `ArrayTypeMismatchException`), and a delegate held in an `object[]` into `Action[]`, or a `string[]` held in an `object[]` into `IList<object>[]`, or an imported type's constructor (`typeof(Uint8Array)`, which has no `TypeId`) held in an `object[]` into `Type[]` (`InvalidCastException`). Between generic or array element types with no reference conversion (`List<A>[]` into `IList<B>[]`), .NET copies up to the first element that does not fit; NScript throws `ArrayTypeMismatchException` before writing anything. An array of another bundle, which has no element type, goes into `object[]` as it is (a number stays unboxed), and into no other array of this bundle. `long[]` to `ulong[]` and back keeps the number, not the bits: `-1` stays `-1` (8, 16 and 32 bits are as on .NET). An enum goes with every integer type, and any boxed number with every enum. An enum copied into an `object[]` is a box of that enum, and a boxed enum does not go into an `int[]` (`InvalidCastException`), as in .NET. A `[JsonType]` counts as `object`. |
| `string.ToLower`, `ToUpper`, `ToLowerInvariant`, `ToUpperInvariant` | JS `toLowerCase` / `toUpperCase`. All four ignore the culture, so `ToLower` acts like `ToLowerInvariant`. JS uses full Unicode case mapping: `"ß".ToUpper()` gives `"SS"` (.NET keeps `"ß"`). A `null` string throws a JS `TypeError`, not `NullReferenceException`. There are no `CultureInfo` overloads. |
| Exception constructors | `()` and `(string message)` on every type except `Exception` (`(string)` only; `new Exception()` does not compile) and `EventBasedException`. The string of `ArgumentOutOfRangeException` and `ObjectDisposedException` is the message; in .NET it is a name. |
| `catch (SomeException e)` | Takes `SomeException` and the types derived from it. An error that JavaScript throws itself (`TypeError`, a cast that fails) is none of them, nor is an exception thrown by another bundle on the page, even an `ArgumentException`. Only `catch (Exception e)`, `catch { }`, or a catch whose type has no run-time type test takes it; with a `when` filter, such a catch takes it only if the filter is true. A value a typed catch does not take goes on to the later `catch` blocks, and is thrown again only if none takes it. Several `catch` blocks and `when` filters work as in C#, with the limits in `docs/language/limitations.md`. |
| Exception base types | `OverflowException` and `DivideByZeroException` derive from `Exception`; there is no `ArithmeticException` or `SystemException`. |
| `object.Equals(a, b)` (static) | Two equal boxes of one type are equal (`(object)1` and `(object)1`), as on .NET. Any other object compares by reference, even when its class overrides `Equals`; .NET calls the override. `List<object>.IndexOf`, `Contains` and `Remove` find an equal box the same way. |
| Runtime errors | The runtime does not throw the new types: a bad index throws `Error`, a bad cast throws a string, dividing by zero gives 0 for `int` and `long` and Infinity for `double`, and `int % 0` gives NaN. They are for your own `throw`. A few places do throw them: `Array.Copy` (the argument types, `ArrayTypeMismatchException`, `InvalidCastException`), `Array.GetValue` / `SetValue` with an index outside the array (`IndexOutOfRangeException`), `Array.IndexOf` with a start outside `[0, Length]` (`ArgumentOutOfRangeException`), and a switch expression with no matching arm (`InvalidOperationException`). |

### `Activator.CreateInstance` works only with parameterless types known at compile time

NScript codegen generates a factory function only for constructors that take parameters (see ADR 0007 / 0008). Parameterless constructors are invoked via `new Type()` from resolved type identifiers. `Activator.CreateInstance(typeof(Foo))` works for compile-time-known types but cannot enumerate types or load them by name at runtime.

### No reflection

There is a `Type` class with `FullName` / `TypeId` / `BaseType`, but enumerating fields, methods, or invoking by name is not supported. Code that depends on `MethodInfo.Invoke`, `FieldInfo.SetValue`, or `Assembly.GetTypes()` will not compile or will fail at runtime. If you need polymorphic dispatch, use interfaces or delegates.

### `string[]` for property bags, not anonymous types

When passing key/value data through interop or to `Logger.*`, use a flat `string[]` of alternating keys and values. C# anonymous objects survive Roslyn but get their property names minified by NScript, breaking JSON serialisation and interop. See [framework-logging.md](../framework-logging.md) for the rationale.

### `DateTime` semantics

`DateTime` wraps a JS `Date`. Methods like `AddDays`, `ToString(format)` work, but `DateTime.Kind`, time-zone-aware conversions, and `DateTimeOffset` are not faithful — the JS `Date` model is a single UTC moment plus host time-zone display. Rely on UTC for any cross-system contract.

### `InternalsVisibleTo` works at the Roslyn level only

The `InternalsVisibleToAttribute` is present in `mscorlib` but marked `[NonScriptable]` — Roslyn honors it for compilation, but it has no runtime effect.

## Diagnostics

| Compile error | Likely cause |
|---|---|
| `The type or namespace name 'X' could not be found` referencing a BCL type | NScript's `mscorlib` does not export it — check `Sources/Framework/mscorlib/` |
| `dynamic` cannot be used | Not supported. See [interop/dynamic.md](../interop/dynamic.md) |
| Method `extern` produces an empty JS function | Missing `[Script("...")]` body — see [interop/attributes.md](../interop/attributes.md) |
| Generated JS calls a method that is undefined at runtime | Likely a `[NonScriptable]` member compiled into a call site that should have been gated by `[Conditional]` |

## Cross-links

- [ADR 0007 — Runtime type model](../adr/0007-define-the-javascript-runtime-type-model.md)
- [ADR 0008 — Class/interface mapping to JS](../adr/0008-define-how-class-and-interface-hierarchies-map-to-javascript.md)
- [ADR 0011 — Arrays as a wrapped substrate](../adr/0011-treat-arrays-as-a-special-wrapped-runtime-substrate.md)
- [Limitations & unsupported C# features](../language/limitations.md)
- [csharp8-todos.md](../../csharp8-todos.md) — current C# 8 status
