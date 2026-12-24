# C# language support and limitations

> **Audience:** *App authors* deciding whether a given C# feature will compile cleanly to JavaScript under NScript.

## TL;DR

NScript supports the **C# 8–14 surface area** for non-ref, non-reflective code targeting `netstandard2.1`. Framework and test-framework projects compile under `<LangVersion>14</LangVersion>`. The translatable subset includes classes, interfaces, generics, LINQ, lambdas, async/await (compiled through state machines into Promises), pattern matching (constant / declaration / discard / relational / logical / negated), records and `record struct`, `with` expressions, `init` and `required` members, C# 12 collection expressions (`T[]` / `List<T>` / list-shaped BCL interface targets; `T[]` / `List<T>` / `IEnumerable<T>` spread sources), C# 12 primary constructors on plain classes, indices and ranges (`x[^1]`, `x[1..3]`), and null-coalescing. The hard exclusions are anything that requires the .NET runtime: `dynamic`, reflection, P/Invoke, `unsafe` / pointers, and iterator methods (`yield return` / `yield break`). The full per-feature breakdown lives in [`csharp9-13-status.md`](./csharp9-13-status.md); residual C# 8 bugs and open items are tracked in [csharp8-todos.md](../../csharp8-todos.md).

> **C# 9–13 caveats:** A handful of corners are **compile-time strict, runtime permissive** — Roslyn enforces them at every call site but no runtime check is emitted: `init` accessors, nullable reference types, and `required` members. `record struct with` raises an actionable `NotImplementedException` from Stage 1 because struct codegen does not preserve value-copy semantics. `[CollectionBuilder]`-attributed user types and `Span<T>` / `ReadOnlySpan<T>` collection-expression targets are explicit non-goals — they depend on `Span<T>`, which has no JS runtime semantics.

## Reference — feature support matrix

| Feature | Status | Notes |
|---|---|---|
| Classes, structs (as classes), interfaces | ✅ Supported | Structs are emitted as classes; value semantics not preserved across assignment. See [ADR 0008](../adr/0008-define-how-class-and-interface-hierarchies-map-to-javascript.md). |
| Generics (open and closed) | ✅ Supported | Type arguments are first-class at runtime via JS function type metadata ([ADR 0007](../adr/0007-define-the-javascript-runtime-type-model.md)). Each `[ImportedType]` is a type argument of its own, except one whose JS class extends a class with a type id (`Error`, `Date`, `RegExp`): it counts as that class. `System.Array` is `ArrayImpl` at run time, the base of every array, so `new int[1] is Array` holds and a native JS array (`NativeArray`) is not an `Array`, as in .NET (#175). A static class has a type id and a name only where `typeof` gives it (a closed generic one too, such as `typeof(Helpers<int>)`); other static classes have neither. |
| `IgnoreGenericArguments` opt-out | ✅ Supported | Skips type-argument emission at instantiation sites; used for type-erased natives. |
| Generic variance (`out` / `in`), array covariance | ✅ Supported | `is`, `as`, casts and `Array.Copy` follow variance as .NET does: a `List<Cat>` is an `IEnumerable<Animal>`, an `IComparer<Animal>` is an `IComparer<Cat>`, a `string[]` is an `object[]` and an `IList<object>`. Value type arguments never vary (`IEnumerable<int>` is not `IEnumerable<object>`). An interface's methods have one slot for all its instantiations, named after its generic definition ([ADR 0008](../adr/0008-define-how-class-and-interface-hierarchies-map-to-javascript.md), #175). Not yet: a type argument that is an interface converts only to itself or a variant of itself, not to an interface it inherits (`IEnumerable<IList<int>>` is not `IEnumerable<ICollection<int>>`), as interfaces record no base interfaces at run time. An explicit `(object[])` cast of an array is not checked: `(object[])(object)new int[1]` does not throw (`as` and `is` are checked). For `Array.Copy` limits see [core.md](../framework/core.md). |
| A class that implements one generic interface twice (`C : IPair<int>, IPair<string>`) | ✅ Supported | Calls to that interface pass the interface type, and the class runs the method of that instantiation. Only such interfaces pay for it. A delegate to one of their methods binds that instantiation's method, or, through a variant view, the one it converts from. Not yet: a `[Script]` body that calls such a method (`@{...IPair`1::Add(...)}`) passes no interface type, so a class that implements it twice runs its first instantiation. Which interfaces count is decided per bundle. |
| Inheritance, virtual dispatch, abstract members | ✅ Supported | Prototype-chain wiring; non-virtual methods are devirtualised ([ADR 0023](../adr/0023-devirtualize-non-virtual-methods-and-inline-trivial-accessors.md)). |
| Interfaces with explicit metadata | ✅ Supported | Metadata maps emitted via `baseInterfaces` ([ADR 0008](../adr/0008-define-how-class-and-interface-hierarchies-map-to-javascript.md)). |
| `[PseudoInterfaceType]` | ✅ Supported | Structural interfaces with no runtime metadata. |
| LINQ-to-Objects | ✅ Supported | Compiled lambdas; `IEnumerable<T>` operators are framework code. |
| Lambdas, closures | ✅ Supported | JS function expressions. A local that a lambda captures is declared with `let` at the start of its block, so each run of a loop body, and each `catch`, has a variable of its own; a simple `catch` variable is the JS catch parameter, and a `catch` with a filter declares its captured locals before the type tests. A variable declared in a `while` or `for` condition (`while (Next(out var v)) list.Add(() => v);`) is new for each run too (`for (let v; ...)`); such a `for` runs its iterator at the end of the body and before each `continue`, so the iterator sees the run's variable. Not yet: a lambda inside a `do`/`while` condition shares one with every run, and in such a `for` a `continue` inside a `try` runs the iterator inside the `try`: before its `finally` (C# runs it after), and an exception the iterator throws is caught by the `try`'s `catch`, after which the body goes on and runs the iterator again (in C# it leaves the loop). |
| `async` / `await` | ✅ Supported | State machine compilation; awaitables back onto JS Promises (`Task` ↔ `Promise`). |
| `Task<T>`, `Promise<T>` | ✅ Supported | `Task` is `[ImportedType]` aliased to JS `Promise`. |
| `IObservable<T>` (Rx) | ⚠️ Partial | `Sunlight.Framework.Observables` provides the reactive contract used by templates; it's *not* a port of System.Reactive. |
| Pattern matching (basic — `is Type`, `case`) | ✅ Supported | Type tests compile to `instanceof` plus metadata checks. A `case` label takes the same patterns and `when` clauses as a switch expression arm. On an `object`, an interface or a `T`, a constant number, `bool` or `char` matches a box of its own type, or a raw JS value such as JSON gives: a raw `5` matches `5L` too. A boxed enum is a box of its enum, as in .NET: `o is E`, `o.GetType()` and `Equals` see the enum, and an enum constant matches a box of its own enum, not a boxed `int`. A constant or relational pattern (`5`, `E.One`, `> 5`) also matches a raw JS number of that value, as JSON gives; a type test (`is int`, `int x`) does not, so a raw JSON number is not an `int`. A match binds the value, not the box. A library built by an older compiler boxes an enum constant (`object o = E.One`) as an `int` until it is recompiled. |
| Switch expressions | ✅ Supported | Constant / declaration / discard / relational / logical / negated / property (including extended `{ A.B: ... }`) and list arms all lower through the shared `PatternMatcher`. Positional patterns are still open — see [`csharp9-13-status.md`](./csharp9-13-status.md). When no arm matches, it throws `InvalidOperationException`, as on .NET (there the type is `SwitchExpressionException`, a subclass). Every kind of arm can have a `when` clause. |
| Property patterns (`{ X: 1 }`, `{ A.B: 1 }`, `T { } v`) | ✅ Supported | Issue #73; see [`csharp9-13-status.md`](./csharp9-13-status.md). |
| List patterns (`[1, .., var last]`, `[_, .. var rest]`) | ✅ Supported | Issue #73. Arrays, strings and types with an `int` indexer; a slice capture on an array or a string only (`NSC0170` otherwise). See [`csharp9-13-status.md`](./csharp9-13-status.md). |
| Positional patterns | ❌ Open work | Build error `NSC0170` with file and line. A pattern inside a call the build leaves out (a `[Conditional]` method whose symbol is not defined, or a partial method with no implementation) is not emitted, so it gives no error: `Debug.Assert(p is (1, 2))` fails a Debug build but not a Release one. Positional patterns (`(1, 2)`, `Point(1, 2)`, `var (x, y)`) are tracked in [`csharp9-13-status.md`](./csharp9-13-status.md). |
| Indices and ranges (`x[^1]`, `x[1..3]`) | ✅ Supported (Phase F6) | `^x` and `x..y` lower to `new System.Index(...)` / `new System.Range(...)`. `arr[^1]` / `list[^1]` / `string[^1]` lower to `instance[idx.GetOffset(instance.Length-or-Count)]`; `arr[range]` lowers to `RuntimeHelpers.GetSubArray<T>(arr, range)` (before #73 it read `arr[range]` as an element and gave `undefined`; now run in V8 by `Lang11ListPatternExecutionTests`). Range slicing on `List<T>` and `string` is deferred to a follow-up (no `List<T>.Slice` facade member; `string.Substring`-by-Range needs more wiring). Validated in `Lang8IndexRangeTests.cs`. |
| Null-coalescing `??`, `??=` | ✅ Supported | `??=` is supported. |
| Null-conditional `?.`, `?[]` | ✅ Supported | Compiled to JS short-circuit chains. |
| Tuples, deconstruction | ✅ Supported | `ValueTuple` emits as a class; deconstruction is sugar over field reads. |
| Local functions | ✅ Supported | Including static local functions. |
| `using` declarations | ❌ Open work | Listed in C# 8 todos. |
| Nullable reference types (NRT) | ⚠️ Annotation-only | NScript respects `?` for code-gen but does not enforce non-null at runtime. |
| Nullable value types (`int?`) as a type test | ⚠️ Partial | `o as X?` on an object gives the value of a box of `X`, else `null`, as .NET. With `X` a type parameter (`o as T?`), or the source a `T` that holds a number, it gives `null`. `IList.IndexOf`, `Contains` and `Remove` on a `List<X?>` find nothing. |
| Default interface methods | ❌ Open work | Listed in C# 8 todos. |
| `dynamic` | ❌ Not supported | No DLR equivalent on the JS target. Use `[Script]` or `object` casts. |
| Reflection (`Type.GetMethod`, `Activator.CreateInstance` with args, `RuntimeTypeHandle`) | ❌ Not supported | Limited surface only — `typeof(T)` works for the runtime type model; full reflection does not. See [framework/core.md](../framework/core.md). |
| Iterators (`yield return`, `yield break`) | ❌ Not supported | The state-machine lowering for iterators isn't ported. Build collections eagerly or use Observables. |
| Asynchronous streams (`IAsyncEnumerable<T>`) | ❌ Open work | Listed in C# 8 todos. |
| `unsafe`, pointers, `stackalloc` | ❌ Not supported | No native memory model on the JS target. |
| P/Invoke, `[DllImport]` | ❌ Not supported | No interop boundary — use `[Script]` for native JS instead. |
| `lock` / monitors | ⚠️ No-op | JS is single-threaded; `lock` compiles but provides no synchronisation. |
| `try` / `catch` / `finally` | ⚠️ Filters run late | Compiled to JS `try`/`catch`/`finally`. `catch (FormatException e)` takes that type and the types derived from it; any other value goes on to the later `catch` blocks, and is thrown again only if none takes it. `catch (Exception e)` and `catch { }` take everything, even a thrown string. An error that JavaScript throws itself, such as the `TypeError` of a null dereference, is only an `Exception`. A type with no run-time type (`[Extended]`, `[ImportedType]`, `[JsonType]`, the `T` of an `[IgnoreGenericArguments]` method) cannot be tested, so its `catch` takes everything (waits for the type redesign, #175). Several `catch` blocks are tried in order, as in C#; one that takes everything ends the list, so the blocks after it never run. A `when` filter is tried with its type, in order; a filter that throws is taken as false, as in .NET. Unlike .NET, a filter runs after the `finally` blocks inside the `try`. A bare `throw;` throws again the value its `catch` caught, even after the block assigns the catch variable. |
| `throw` expressions (`x ?? throw e`, `b ? x : throw e`, a switch arm, an expression body) | ⚠️ Two bugs | Work, but for two things in the thrown value. `this` (so any instance member) can be the wrong object, unless the throw is in a lambda. `await` gives JS that does not load. Use a `throw` *statement* for those. Tracked in [csharp8-todos.md](../../csharp8-todos.md). |
| `params T[]` | ✅ Supported | Variadic JS calls. |
| Operator overloading | ✅ Supported | Operators emit as static methods. |
| Extension methods | ✅ Supported | Static methods invoked with instance syntax. |
| `string` interpolation `$"…"` in C# files | ✅ Supported | Verbatim and raw forms included. Emitted as a JS `+` chain that runs when the string is made. A null hole, or one whose `ToString` returns null, prints nothing, as on .NET. Not .NET: `bool` prints `true` / `false`; a class or struct with no `ToString` override prints `[object Object]`, and so does a tuple. |
| A `const` interpolated string | ✅ Supported | The C# compiler makes it one string: the JS has one literal. |
| An enum in a hole | ⚠️ Partial | Its name is looked up when the string is made; a value with no name prints its number, as on .NET. Not .NET: a `[Flags]` combination, a nullable enum and an enum passed as a generic `T` print the number. |
| An enum declared `[Extended]`, `[ImportedType]` or `[JsonType]` (such as `XmlNodeType`) | ⚠️ Partial | NScript makes the enum's type in the bundle, as for any other enum, and `ToString()` prints the name. Not .NET: a hole and `string +` print the number. |
| A non-private instance field on a `[JsonType]` | ❌ Not supported | Build error for any non-private instance field (#201): `JSON Type: '...' can't have non-private instance fields`, or `Imported Type: '...' can not have fields` when the type also has an `extern` property. Declare JSON keys as `extern` properties: `public extern string Name { get; set; }`. See [json-and-imported-types.md](../interop/json-and-imported-types.md). |
| `CanvasContext` and `Rendering` as a run-time type | ❌ Not supported | Browsers have no constructor with these names. A type argument (`List<CanvasContext>`) stops the bundle at load with a `ReferenceError`; `typeof` throws it when that line runs. For a canvas, use `CanvasContext2D`. |
| Alignment and format in a hole (`{n,5}`, `{n:X2}`) | ❌ Not supported | Build error `NSC0169` with file and line. A call that the build omits, such as `Debug.Assert(ok, $"{x:0.0}")` in Release, is not checked. |
| `string` + non-string | ✅ Supported | JS calls `toString` on the operand. Not .NET: an enum prints its number; null prints `null`, including a null `int?`; two null strings added together are not a string. A bundle with such a conversion replaces `Function.prototype.toString`: a type prints its name. |
| A lone surrogate (`"\uD83D"`) in a string literal in a method body | ✅ Supported | The literal keeps its UTF-16 code unit; the JS gets a `\uD83D` escape (#173). |
| A lone surrogate in an attribute string argument, such as `[Script("return '\uD83D';")]` | ✅ Supported | The C# compiler stores it in the attribute blob as bytes that are not valid UTF-8 (`ED A0 BD` for `\uD83D`). Mono.Cecil reads those as U+FFFD, so NScript reads such strings again from the blob and keeps the code unit (#198). In JS it becomes a `\uD83D` escape. |
| An object turned into text by JavaScript itself | ⚠️ Not seen | The compiler keeps the `ToString` overrides where it sees a conversion ([ADR 0022](../adr/0022-demand-driven-conversion-and-dead-code-elimination.md)): a string `+`, `string.Format`, `string.Concat`, `NativeArray.Join`, a `+` in a skin with an operand that may be an object (not a literal, nor a string, number, `bool`, `char` or enum property), and a call of `ToString` in C#. It does not see a conversion inside your own `[Script]` body, `ToLocaleString()`, or an object given to a DOM property. If the bundle has no other conversion, that prints `[object Object]`. Name the method in the script: `value.@{[mscorlib]System.Object::ToString()}()`. |
| Numeric `decimal` | ⚠️ Maps to `number` | No 128-bit decimal in JS; loss of precision past 2^53. |
| Numeric `long` / `ulong` | ⚠️ Maps to `number` | Loss of precision past 2^53. Use `BigInt` via `[Script]` for large integers. |
| `DateTime`, `TimeSpan` | ⚠️ Limited | Maps to JS `Date`; only the subset shipped in `mscorlib` is available. See [framework/core.md](../framework/core.md). |

## Reference — feature → emission summary

```mermaid
flowchart LR
    A[C# Source] --> B{Roslyn frontend}
    B -- Bound expressions --> C[BondToAst]
    C --> D[JST]
    D --> E{cs2jsc emit}
    E --> F[JavaScript]

    subgraph Lowered features
      L1[async/await<br/>→ state machine]
      L2[lambdas<br/>→ JS functions]
      L3[generics<br/>→ runtime type args]
      L4[LINQ<br/>→ method chains]
    end

    B -.-> L1
    B -.-> L2
    B -.-> L3
    B -.-> L4
```

All C# constructs lower into the JST tree first; cs2jsc emits from JST to JavaScript.

## Examples

### What works

```csharp
public async Task<List<TodoDto>> LoadAsync()
{
    var resp = await fetchClient.GetAsync("/api/todos");
    var json = await resp.Content.ReadAsStringAsync();
    return ((TodoDto[])JSON.Parse(json))
        .Where(t => !t.Completed)
        .OrderBy(t => t.Title)
        .ToList();
}
```

LINQ + async + lambdas + generics — all standard NScript output.

### What doesn't (yet)

```csharp
// ❌ yield return — iterators not supported
public IEnumerable<int> Counter()
{
    for (int i = 0; i < 10; i++) yield return i;
}

// ❌ dynamic
public void Print(dynamic x) => Console.WriteLine(x.Value);

// ✅ throw expression
var name = input ?? throw new ArgumentNullException(nameof(input));

// ❌ throw expression whose thrown value uses `this` or `await` (open bug)
var label = input ?? throw new ArgumentException(this.Name);
```

For iterators, return a materialised `List<T>` or expose an `ObservableCollection<T>`. For `dynamic`, cast to `object` and route through `[Script]` if you genuinely need member access on an untyped JS value. For a `throw` expression whose thrown value uses `this` or `await`, use a `throw` statement until [csharp8-todos.md](../../csharp8-todos.md) closes the bug.

## Known gotchas

### Structs do not have value semantics

A `struct Point { int X; int Y; }` compiles to a JS class. Assignment copies the *reference*, not the fields. Code that relies on struct copy semantics (e.g. mutating a `List<Point>` element via `list[i].X = 5`) will not behave like .NET. Prefer immutable patterns (`with`-style copies) or use classes explicitly.

Two separate copies of a plain struct or a tuple are not equal through `object.Equals` or `EqualityComparer<T>.Default`, even when their fields match. A record with such a member therefore compares unequal where .NET says equal. A `record struct` member, or a struct that overrides `Equals`, compares by value.

`EqualityComparer<T>.Default`, and so a record, calls `Equals(object)`. A type that implements only `IEquatable<T>.Equals(T)` compares by reference; .NET would call `Equals(T)`. Override `Equals(object)` as well.

### A nested generic type cannot reuse a type parameter name

`class Outer<T> { class Inner<T> { } }` fails to compile to JavaScript with "An item with the same key has already been added. Key: T". C# only warns about it (CS0693). Give the inner type parameter its own name. This holds for classes and records.

### `long` precision silently lost above 2^53

There is no `long` in JavaScript. NScript emits `number`. Computations beyond `Number.MAX_SAFE_INTEGER` (≈ 9 × 10¹⁵) lose precision with no error. For larger ranges, route through `BigInt` via `[Script]`.

### `lock` compiles but is a no-op

JS is single-threaded; `lock(obj) { ... }` emits as a bare block. This is silent — the code runs, but you don't get critical-section semantics. There is no scenario where you need a lock in NScript.

### `decimal` is `number`

`decimal d = 0.1m + 0.2m;` produces `0.30000000000000004` in JS. If you need exact-decimal arithmetic for currency, do the math in cents (integers) or pull a JS bignum library via `[Script]`.

Converting an `int` variable to `decimal` (`decimal d = n;`) throws `InvalidCastException` at run time: "Unable to cast a raw value to System.Decimal". A `decimal` that arrives as a number, such as from JSON, works.

### Reflection is limited to the runtime type model

`typeof(T)`, `obj.GetType()`, basic `IsAssignableFrom` work. `Type.GetMethod`, `MethodInfo.Invoke`, `Activator.CreateInstance(type, args)`, `Expression`-tree reflection — none of those work. Code that needs them (DI containers, serializers, mappers) must be specialised for NScript's metadata model — usually via `IocContainer` (registration-driven, not reflection-driven) or attribute-driven plugins.

### `[Conditional("DEBUG")]` strips at the *caller's* compilation

If you ship a Release-built framework, `Logger.Debug(...)` calls inside *your app* (Debug-built) still emit, but calls from inside the Release framework are stripped. Mix-and-match builds are normal — be aware that diagnostic depth depends on which assembly's call site is doing the logging.

### NRT annotations don't enforce at runtime

`string?` vs `string` is a compile-time hint. The emitter doesn't generate null-checks. Treat NRT as documentation; defensive checks are still on you for boundaries.

### Delegates carry no delegate type

A delegate is a plain JS function; a combined delegate (`a + b`) is a function over its list of callbacks. `==` and `!=` compare those callbacks in order, as C# does, but not the delegate type: `Action x = Foo; MyAction y = Foo;` gives `(Delegate)x == (Delegate)y` true, where C# says false because the types differ. Comparing two delegates of different types only happens through `System.Delegate`, so code that keeps its delegate types apart is unaffected.

### `Task` and `Promise` are the same runtime object

NScript's `Task` is an `[ImportedType]` over JS `Promise`. `await task` and `await promise` are interchangeable. There is no separate scheduler — `Task.Run` doesn't fork a thread; it just defers via a microtask.

## Diagnostics

| Symptom | Cause |
|---|---|
| `'yield' is not supported` | Iterator method — rewrite as eager list or `ObservableCollection<T>` |
| `dynamic is not supported` | Use `object` + cast / `[Script]` instead |
| `Cannot invoke method 'Foo' via reflection` | Reflection isn't supported; build the call site statically |
| `Activator.CreateInstance with parameters not supported` | Only parameterless `Activator.CreateInstance<T>()` is supported |
| Wrong arithmetic on large integers | `long` precision loss past 2^53 |
| `Cannot find type 'IAsyncEnumerable'` | Async streams not yet supported |
| `NSC0169` | Alignment or format in an interpolated string hole — call `ToString` / pad yourself, then interpolate the result |
| `NSC0170` | Positional pattern, or a list pattern NScript cannot read (an `Index`-only indexer, or a slice capture on a type other than an array or a string) — test the members yourself, for example with a property pattern or in a `when` clause |
| `NSC0171` | A `[JsonType]` record, or a use of one, that has no plain-object form, such as inheritance, a `DateTime` property or `ToString` — see [JSON records](../interop/json-and-imported-types.md#jsontype-records) |

## Cross-links

- [`csharp9-13-status.md`](./csharp9-13-status.md) — full per-feature C# 9–13 support matrix with empirical evidence
- [csharp8-todos.md](../../csharp8-todos.md) — open C# 8 work items and residual bugs
- [Getting started](../getting-started/README.md) — day-1 pitfalls
- [Framework Core](../framework/core.md) — BCL surface details
- [Interop attributes](../interop/attributes.md) — opt-outs and emission control
- [`[Script]` and dynamic JS](../interop/dynamic.md) — escape hatch for unsupported APIs
- [ADR 0007 — Runtime type model](../adr/0007-define-the-javascript-runtime-type-model.md)
- [ADR 0008 — Class & interface mapping](../adr/0008-define-how-class-and-interface-hierarchies-map-to-javascript.md)
