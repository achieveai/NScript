# `[ImportedType]`, `[JsonType]`, and `[PseudoInterfaceType]`

> **Audience:** *App authors* and *binders* writing typed wrappers around native JS APIs or JSON payloads.

## TL;DR

NScript models native JavaScript objects via three attributes that all sit at the type level and all carry compile-only semantics ([ADR 0010](../adr/0010-model-native-javascript-types-through-attributed-clr-facades.md)):

- `[ImportedType]` — the type *is* a real JS object (`Element`, `Date`, `Promise`). Member access compiles to direct field/method calls. NScript never allocates an instance — `new T()` calls the underlying JS constructor.
- `[JsonType]` — the type is a plain JSON record (e.g. `ClientRect`, `IDBObjectStoreParameters`). An `extern` scalar property compiles to direct access (`obj.x`). An `extern` array or `List<T>` property goes through a helper that caches its wrapper in `importedExtension`. A property with a body still compiles to a call of its accessor, and private instance fields are stored in `importedExtension` too. A C# `record` can be a `[JsonType]` too: see [JSON records](#jsontype-records).
- `[PseudoInterfaceType]` — the type is a structural interface. No runtime metadata is emitted; assignability is by shape, not nominal. Useful for callback signatures.

## Reference — runtime emission shape

| Attribute | C# `obj.X` compiles to | C# `new T()` compiles to | C# `obj is T` |
|---|---|---|---|
| `[ImportedType]` | `obj.x` (or `obj.X` with `[PreserveCase]`) | `new T(...)` (calls native constructor) | Direct `instanceof` against the native global |
| `[JsonType]` | `extern`: `obj.x` (or `obj.X` with `[PreserveCase]`), or a helper call for an array or `List<T>`. With a body: a call of the accessor | `{}` (empty object literal) | Always `true` for any non-null object — JSON has no class identity |
| `[JsonType]` record | `obj.X` | `{ X: ... }` (literal of the constructor arguments) | Always `true` for any non-null object — JSON has no class identity |
| `[PseudoInterfaceType]` | `obj.x` (no metadata, structural) | Compile error — pseudo-interfaces aren't constructible | Always `true` for any non-null object |
| (default — neither) | `obj.get_X()` | `new $T(...)` (NScript-managed) | NScript metadata check |

## Reference — when to choose which

```mermaid
flowchart TB
    Q1{Does this type<br/>represent a real<br/>native JS object?}
    Q1 -- yes --> Q2{Is it a function-shaped<br/>callback or option<br/>structural type?}
    Q2 -- yes --> A1["[PseudoInterfaceType]"]
    Q2 -- no --> A2["[ImportedType]"]
    Q1 -- no --> Q3{Is it a plain<br/>data record passed<br/>to/from JSON, IndexedDB,<br/>or a config bag?}
    Q3 -- yes --> A3["[JsonType]"]
    Q3 -- no --> A4["No interop attribute —<br/>regular NScript class"]
```

## Quick start

### `[ImportedType]` — wrap a real native JS class

```csharp
using System.Runtime.CompilerServices;

[ImportedType, IgnoreNamespace]
public sealed class Promise
{
    public extern Promise(Action<Action<object>, Action<object>> executor);
    [PreserveCase] public extern Promise Then(Action<object> onFulfilled);
    [PreserveCase] public extern Promise Catch(Action<object> onRejected);
}

// Usage:
var p = new Promise((resolve, reject) => resolve("done"));
p.Then(v => Console.WriteLine(v));

// Emits:
// var p = new Promise(function(resolve, reject) { resolve("done"); });
// p.then(function(v) { Console.WriteLine(v); });
```

`[PreserveCase]` is needed because NScript lowercases method names by default; native APIs don't.

### `[JsonType]` — typed shape over a JSON object

```csharp
[JsonType]
public sealed class ClientRect
{
    public extern double Top { get; }
    public extern double Left { get; }
    public extern double? Width { get; }
    public extern double? Height { get; }
}

// Usage from a DOM call:
ClientRect r = element.GetBoundingClientRect();
double area = r.Width.Value * r.Height.Value;
```

`extern` properties on `[JsonType]` — there is no body to emit. The compiler produces direct property access (`r.width`). A key that is missing from the JSON reads as `undefined`, which compares equal to `null`.

### `[PseudoInterfaceType]` — callback shape

```csharp
[PseudoInterfaceType]
public interface IDragHandler
{
    void OnDragStart(MouseEvent e);
    void OnDragEnd(MouseEvent e);
}

// Any object literal with these methods satisfies the interface — no class declaration needed.
```

## Examples

### Reading from a `[JsonType]` returned by a native call

```csharp
[JsonType, IgnoreNamespace]
public class IDBObjectStoreParameters
{
    public extern bool? AutoIncrement { get; set; }
    public extern string KeyPath { get; set; }
}

// Construct as plain literal:
var opts = new IDBObjectStoreParameters { AutoIncrement = true, KeyPath = "id" };
db.CreateObjectStore("todos", opts);
// Emits: db.createObjectStore("todos", { autoIncrement: true, keyPath: "id" });
```

The object literal initializer pattern is the only legal construction form for a `[JsonType]` class — there's no constructor body. A record takes constructor arguments instead.

### `[JsonType]` records

A positional record can describe a JSON object ([ADR 0027](../adr/0027-lower-jsontype-records-to-plain-json-objects.md)):

```csharp
[JsonType]
public record PersonDto(string Name, int Age);

var ada = new PersonDto("Ada", 36);          // { Name: "Ada", Age: 36 }
var older = ada with { Age = 37 };           // a new object; ada is unchanged
var same = ada == (PersonDto)JSON.Parse(s);  // compares Name and Age
```

The value is a plain JS object, so it needs no conversion before `JSON.Stringify` or after `JSON.Parse`. A record without the attribute stays a class.

- **Keys** are the C# property names exactly (`Name`, not `name` as in a `[JsonType]` class), and minification keeps them. `[property: ScriptName("name")]` on the parameter gives another key, which must be a JavaScript identifier (`class` is fine, `a-b` is not).
- **`==`, `!=` and `Equals`** compare the declared properties when the static type is the record. A missing key equals `null`, but not `0` or `false`. This also holds for a key that every object inherits, such as `constructor`, but a plain read of such a missing key gives the inherited function. Keys that the record does not declare are ignored.
- **`with`** copies the declared properties only, so it drops any other key of a parsed object.
- **Through `object` or an open generic `T`** the comparison is by reference, because the object does not carry its type. That includes `EqualityComparer<T>.Default`, and so collections such as `Dictionary` that use it.
- **`ToString` through `object` or an open generic `T`** gives `[object Object]`, not the C# record text, and is not a build error.
- **`GetHashCode`** is always `0`. This is valid but makes a hash table slow.
- **`is` and casts** check nothing but null, as for a `[JsonType]` class, and parsing validates nothing.

These are build errors (`NSC0171`) with file and line: inheritance or an interface, a record struct, a generic record, members other than the positional properties, your own version of a record member, a property type other than `string`, `bool`, `int`, `double`, an enum or their nullable forms, a key that is not a JavaScript identifier, the keys `importedExtension`, `toJSON`, `__proto__`, `toString` and `toLocaleString`, two properties with one key, and the use of `ToString` (also in `$"{p}"` and `"" + p`), `Deconstruct`, a method as a delegate (`p.Equals`), a conversion to an interface (also of a `foreach` element or an array) or the record as a type argument that has an interface constraint (`where T : IEquatable<T>`). An unconstrained `T` is accepted. For generic types, the conversion check follows at most 8 levels of nesting and 1,000 conversions, nearest first; a use beyond that is not reported.

### Mixing `[ImportedType]` and `[JsonType]`

```csharp
[ImportedType, IgnoreNamespace, ScriptName("XMLHttpRequest")]
public sealed class XMLHttpRequest
{
    public extern XMLHttpRequest();
    [PreserveCase] public extern void Open(string method, string url, bool async);
    [PreserveCase] public extern void Send(object body);
    [PreserveCase] public extern string ResponseText { get; }
}

[JsonType]
public class TodoDto
{
    [PreserveCase] public string Id { get; set; }
    [PreserveCase] public string Title { get; set; }
}

// Combined usage:
var xhr = new XMLHttpRequest();
xhr.Open("GET", "/api/todos/1", true);
xhr.Send(null);
// Later:
TodoDto todo = (TodoDto)JSON.Parse(xhr.ResponseText);
Console.WriteLine(todo.Title);
```

`[ImportedType]` for the live XHR object; `[JsonType]` for the parsed payload. The cast to `TodoDto` is a no-op at runtime — it's purely for static typing.

### `[PseudoInterfaceType]` for option bags

```csharp
[PseudoInterfaceType]
public interface IFetchOptions
{
    string Method { get; }
    Dictionary<string, string> Headers { get; }
    string Body { get; }
}

// Any anonymous-shaped object satisfies this:
DoFetch("/api/save", new { Method = "POST", Body = "..." });
```

Useful for option bags that you only pass on and never construct by type.

## Known gotchas

### Array and `List<T>` properties of a `[JsonType]` are wrapped — codegen plugins must mirror it

A scalar property compiles to `obj.fieldName`. An array or `List<T>` property compiles to a helper that converts the native array and caches the wrapper in `obj.importedExtension`. A converter plugin that emits an `InlineObjectInitializer` must therefore put the native array, not the wrapper, under such a key, or use a regular NScript class with a real constructor instead. See [JST codegen rules](../compiler/plugins.md).

### `[ImportedType]` instances are not serializable across some boundaries

`structuredClone(element)` — `element` is an `[ImportedType]` `Element`, but cloning fails because DOM nodes aren't structured-cloneable. The attribute does *not* certify cloneability; it just says "this is a native object." Check the underlying object class before using it with structured-clone-based APIs (postMessage, IndexedDB, Worker transfer).

### Casting between `[JsonType]` types is always a no-op

`(TodoDto)anyJsonObject` always succeeds at runtime. `[JsonType]` has no class identity. If you need real type discrimination, encode a `Type` field and check it explicitly:

```csharp
if ((string)JSON.Parse(s).Type == "Todo") { ... }
```

### `[PseudoInterfaceType]` cannot be used as a generic constraint with `is`

`obj is IFoo` where `IFoo` is `[PseudoInterfaceType]` is always `true` (or `obj != null`) — there's no runtime metadata to test. Don't pivot logic on pseudo-interface checks.

### Native members are `extern`; managed members live in the side object

A member that maps to native JS must be `extern`: a `[JsonType]` JSON key, or an `[ImportedType]` property, method or event. There is no body to emit. A plain member compiles to direct access (`obj.name`, `obj.doThing(x)`). Two kinds go through generated helpers instead:

- A property, parameter or return type that NScript wraps (an array or `List<T>`, for example). The helper converts between the native array and the wrapper, as `TestImportedType__get_TheArray` and `TestImportedType__ProcessData` do.
- An imported event. `add_`/`remove_` helpers call `EventBinder`.

A member with a body is a managed member, not a native one. It compiles to a helper that takes the object as `this_`. Its private fields, and the backing field of a non-`extern` auto-property, live in the hidden side object described in the next section. A managed auto-property such as `public string Name { get; set; }` still needs at least one `extern` member beside it: with none, the converter rejects the facade (`does not have any extern member`). Next to other `extern` members it compiles, but never reads or writes the JSON key `name`, and `JSON.stringify` skips it. Managed members must not be virtual. A `virtual` or `override` member, a constructor body, or a non-private instance field is a converter error. `TestJsonType.js`, `TestImportedType.js` and `PsudoTypeSimple.js` in `ImportedTypeConverterTest` pin the emitted JS.

### No non-private instance fields on a `[JsonType]`

A JSON key is an `extern` property: `public extern string Name { get; set; }` reads and writes `obj.name`. A non-private instance field (public, internal or protected) is a build error. With only fields the message is `JSON Type: '...' can't have non-private instance fields`; with an `extern` property as well it is `Imported Type: '...' can not have fields`. NScript keeps fields of these types in a hidden side object. Plain JSON construction does not create it; a managed member can create it lazily when it runs. So `new Dto { Name = "x" }` gave JS that does not load and `dto.Name = "x"` threw a `TypeError` (#201). A private field still compiles.

### `[JsonType]` properties named with `[PreserveCase]` to match server payload

If your JSON server returns `{"Title": "..."}`, you must add `[PreserveCase]` to the matching C# property — otherwise the emitter will look for `title` and get `undefined`.

### `null`-checks against `[JsonType]` results

A missing key reads as `undefined`. It counts as `null` in a nullable type, but a non-nullable `int` or `bool` property holds `undefined` too, not `0` or `false`. Use `double?`, `int?`, `string` (which already nulls), and check explicitly.

## Diagnostics

| Symptom | Cause |
|---|---|
| `obj.title is undefined` reading a JSON property | Server casing mismatch — add `[PreserveCase]` |
| `(MyDto)obj` returns the wrong-shaped object | `[JsonType]` casts are no-ops; runtime never validates the shape |
| Plugin-generated literal doesn't satisfy `[JsonType]` consumer | An array or `List<T>` property holds the wrapper instead of the native array; emit the native array |
| `NSC0171` on a record | The record, or a use of it, has no plain-object form; see [JSON records](#jsontype-records) |
| `new T()` on a `[PseudoInterfaceType]` fails to compile | Pseudo-interfaces are not constructible; create an anonymous-typed object literal |
| Native API call gets `obj.foo` not `obj.Foo` | Missing `[PreserveCase]` on the wrapper member |
| `Cannot find name 'someProp'` at runtime | The wrapper declares a property name that the underlying JS object doesn't use; adjust `[ScriptName]` |

## Cross-links

- [ADR 0010 — Imported types pattern](../adr/0010-model-native-javascript-types-through-attributed-clr-facades.md)
- [Interop attributes reference](attributes.md)
- [`[Script]` blocks and dynamic JS](dynamic.md)
- [Framework Web & DOM](../framework/web.md)
- [Compiler plugins (JST codegen rules)](../compiler/plugins.md)
