# ADR 0027: Lower `[JsonType]` records to plain JSON objects

- Status: Accepted
- Date: 2026-12-23
- Deciders: NScript owner (approved the design and the three decisions below)
- Technical Area: Compiler / Stage 2 converter, JSON interop

## Context

A `[JsonType]` class with `extern` properties is the supported way to describe a JSON payload
([ADR 0010](./0010-model-native-javascript-types-through-attributed-clr-facades.md)). C# records
would be a shorter form with `with` and value equality:

```csharp
[JsonType]
public record PersonDto(string Name, int Age);
```

The wanted behaviour is:

- `new` yields a plain JS object `{ Name: "Ada", Age: 36 }`, usable with `JSON.stringify` and `JSON.parse`.
- `with` copies the object and changes the given fields.
- `==` compares field by field.
- It is opt-in. Ordinary records stay classes.

None of this compiles today.

### How to read this record

- **[C]** = confirmed by reading source. **[I]** = inferred. Nothing was compiled or run for this design.
- The lowering, rejections and scenarios are proposals unless a line is marked.
- Line numbers were checked at `d881a933`.

Path prefixes:

- `Conv/` = `Sources/Compiler/NScript.Converter/`
- `Expr/` = `Conv/ExpressionsConverter/`
- `TSC/` = `Conv/TypeSystemConverter/`
- `Csc/` = `Sources/Compiler/NScript.Csc.Lib/`
- `Bond` = `Sources/Compiler/JsCsc.Lib/BondToAst.cs`
- `Rec/` = `roslyn/src/Compilers/CSharp/Portable/Symbols/Synthesized/Records/`

### The virtual-method rejection

**Where [C].** `GetTypeKind`, `Conv/ConverterContext.cs:1384-1390`: "can not have virtual method
implementation". The flag is set at 1316-1319 for any method that is virtual, not abstract and not
extern. Lines 1392-1398 reject remaining non-final virtual or abstract slots.

**What it protects [I].** Imported and JSON objects have no NScript prototype, so an override has
nowhere to live. A virtual call would miss it or reach `Object.prototype`.

**Two record forms fail at different checks [C].**

- `record Dto { extern ... }` has an extern member, so it enters the block at 1366 and is rejected at 1384.
- `PersonDto(string Name, int Age)` has none, because its accessors have bodies (`IsExtern`, 861-868).
  It skips that block and fails at 1456-1462: "does not have any extern member".

Removing only the virtual check would not enable positional records. Next in the way [C]:

- constructors: 1484-1490 and 1517-1523;
- on the extern path, the non-nullable `int` backing field: 1342-1346 and 1408-1414.

| Member | Unsealed record trips it | Sealed record trips it |
| --- | --- | --- |
| `Equals(object)`, `GetHashCode`, `ToString` | yes [C: `Rec/SynthesizedRecordObjectMethod.cs:16`] | yes [C] |
| `Equals(T)` | yes [C: `Rec/SynthesizedRecordEquals.cs:23-25`] | yes [I]: it implements `IEquatable<T>`, so IL should mark it virtual and final, and line 1316 ignores `IsFinal` |
| `<Clone>$` | yes [C: `Rec/SynthesizedRecordClone.cs:40`] | no [C] |
| `EqualityContract` | yes [C: `Rec/SynthesizedRecordEqualityContractProperty.cs:28-32`] | no, when the base is `object` [I] |
| `PrintMembers` | yes [C: `Rec/SynthesizedRecordPrintMembers.cs:47`] | no, when the base is `object` [C] |
| `==`, `!=`, `Deconstruct`, constructors, positional accessors | no [I] | no [I] |

Requiring `sealed` does not solve the problem.

### How `[JsonType]` works today

| Feature | Today [C] | Implication for records [I] |
| --- | --- | --- |
| `new T { X = 1 }` | Emits a literal and discards the constructor expression (see below) | Constructor arguments would be lost |
| `new T()` | Emits `{}` (`Expr/NewObjectConverter.cs:82-90`) | Not enough for a positional constructor |
| `new T(args)` | Emits JS `new <type>(args)` (`Expr/NewObjectConverter.cs:92-104`). A JSON type resolves to `Object` (`TSC/RuntimeScopeManager.cs:710-713`). Instance constructor bodies are skipped (`TSC/TypeConverter.cs:425-427`) | Would give `new Object("Ada", 36)`, a String object. Needs its own branch |
| Property access | Direct when both accessors are extern, not wrapped and not renamed (`Conv/ConverterContext.cs:1134-1143`; `Expr/PropertyReferenceConverter.cs:165-228`) | Auto-property accessors must be classified as JSON accessors |
| Key names | camelCase by default (see below) | Records need a different default to give `Name` |
| `importedExtension` | Holds private fields (`TSC/ResolverHelper.cs:79-85`) and cached wrappers for `T[]` and `List<T>`. Created lazily (`TSC/MethodConverter.cs:2360-2393`). Its `toJSON` returns `undefined` (`Sources/Framework/mscorlib/Object.cs:65-69`) | Scalar records never need it. Copies must not share it |
| Cast and `as` | Unchecked; return the value (`Expr/TypeCheckConverter.cs:120-130`) | `(PersonDto)Json.Parse(s)` works but validates nothing |
| `is` | Non-null test only (same file, 131-132) | Cannot tell two DTO types apart |
| Runtime type | Shares the type id of `Object` (`TSC/RuntimeScopeManager.cs:1559-1562`) | No per-type dispatch or type arguments |

`docs/interop/json-and-imported-types.md:18` says every read uses `importedExtension(obj, 'x')`.
The code uses direct access for scalars [C]. Correct the page with this work.

#### Evidence: `[JsonType]` classes use camelCase keys

This is the default for `extern` properties. Naming attributes override it.

1. [C] `Conv/ConverterContext.cs:992-997` selects non-implemented members whose declaring type is
   extended or `IsPsudoType`, which includes `JSONType` (1173-1177).
2. [C] Lines 1052-1053 lower-case the first letter:

   ```csharp
   string rv = propertyDefinition.Name;
   name = char.ToLowerInvariant(rv[0]) + rv.Substring(1);
   ```

3. [C] `[ScriptName]` returns its given name (973-978, 1024-1029). `[PreserveCase]` keeps the C# name
   (979-984, 1030-1035).
4. [C] The expected output
   `Test/Compiler/NScript.Converter.Test/TypeConverterTests/SimpleTypeConverter/TestJsonType.js`
   stores `TheArray` as `this_.theArray` and `TheList` as `this_.theList`.
5. [C] `docs/interop/json-and-imported-types.md:193-197` says the same.
6. [C] `Test/Framework/TodoApp/Services/TodoEntities.cs` uses `[ScriptName("Name")]` and similar to get
   PascalCase keys.

#### Evidence: the JSON initializer path discards the clone in `with`

The code path is [C]. The resulting output is [I]. No `[JsonType]` record compiles today, so this is a
latent defect and not a current bug. Ordinary records take the other branch.

1. [C] `Bond:1256-1266` builds `with` as a `<Clone>$` call and passes it as the constructor of an
   initializer node:

   ```csharp
   return new InlinePropertyInitilizationExpression(
       _clrContext,
       location,
       clonedConstructor,
       setters);
   ```

2. [C] `Expr/InlinePropertyInitializerConverter.cs:48-55` converts that constructor only for types that
   are not JSON types:

   ```csharp
   if (!converter.RuntimeManager.Context.IsJsonType(expression.Constructor.ResultType.Resolve()))
   {
       initExpression = ExpressionConverterBase.Convert(converter, expression.Constructor);
   }
   else
   {
       initExpression = inlineObjectInitializer = new JST.InlineObjectInitializer(expression.Location, converter.Scope);
   }
   ```

3. [I] Once the type is `JSONType`, `p with { Age = 37 }` would emit `{ Age: 37 }`. The receiver is never
   evaluated and `Name` is lost. `new PersonDto("Ada", 36) { Age = 37 }` would lose its arguments the same way.

### Nature of each restriction

These are judgements [I] from the code above.

| Restriction | Nature |
| --- | --- |
| No reliable `is`, runtime contract or virtual dispatch | Inherent to untagged plain objects |
| No implemented virtuals; no exposed fields (#201) | Deliberate safety rules |
| No constructor | Unimplemented for the simple positional case; a safety rule for arbitrary bodies |
| Non-extern auto-properties, `with`, field equality | Unimplemented |
| Value equality through `object` or an erased `T` | Inherent without a type tag or a passed comparer |

## Decision Drivers

- `new` must give a real plain object, with no conversion step.
- Built and parsed values must behave the same.
- JSON keys must survive minification.
- Ordinary records and existing `[JsonType]` classes must not change.
- The Roslyn fork must not change.
- Unsupported shapes must fail at build time with a clear message.
## Options Considered

### Option 1: Dedicated lowering for `[JsonType]` records

Treat the record as its own restricted compiler shape. Inline construction, read properties by exact key,
and generate static `copy` and `equals` helpers.

Pros:

- true plain objects and small output
- works on parsed data
- scalar equality does not depend on Roslyn's record bodies or on `EqualityComparer<T>.Default`

Cons:

- a new branch in the compiler
- no value equality through erased types

### Option 2: Ordinary record plus generated `ToJson` / `FromJson`

Pros:

- full record semantics, inheritance and generic equality
- a natural place for validation

Cons:

- `new` is not a plain object, so it does not meet the requested use
- conversion and allocation at each boundary

### Option 3: Plain object with a hidden type tag or prototype

Pros:

- could support `is` and virtual equality

Cons:

- parsed objects have no tag until converted, so built and parsed values differ
- cloning can lose the tag

## Decision

Select **Option 1**. Use Option 2 by hand when a type needs behaviour, validation or polymorphism.
Do not loosen the imported-type rules, and do not run Roslyn's record bodies.

### Accepted decisions

The owner accepted these three:

1. **Keys use the exact C# name.** `Name` gives the key `Name`, although `[JsonType]` classes default to
   camelCase. `[property: ScriptName("name")]` overrides it.
2. **`with` drops undeclared fields.** The copy holds only the declared keys.
3. **Equality through `object` or an open generic `T` stays reference-based.** Field equality applies only
   where the static type is the record.

### Lowering

- **Classification.** Add an early `[JsonType]` record branch to `GetTypeKind`, before the generic checks.
  Detect `<Clone>$`, validate the shape and return `JSONType`. Do not weaken line 1384.
- **Accessors.** Make `IsExtern` true for auto-property accessors of such a record. Existing code then uses
  direct properties and omits the bodies. The test must use metadata only: `GetTypeKind` calls `IsExtern`,
  so calling back would recurse.
- **Names.** Add a record rule at `Conv/ConverterContext.cs:973-1054` that returns the exact C# name and sets
  `isFixedName`, so the key survives minification.

```js
// new PersonDto("Ada", 36)
{ Name: "Ada", Age: 36 }

function PersonDto__copy(o) { return { Name: o.Name, Age: o.Age }; }

function PersonDto__equals(a, b) {
  return a === b || (a != null && b != null
    && eq(a.Name, b.Name) && eq(a.Age, b.Age));
}
// eq(x, y): x === y || (x == null && y == null)
// For double, eq must also treat NaN as equal to NaN, as .NET Equals does.
```

| Operation | Lowering |
| --- | --- |
| Construction | Inline literal. Keep C# argument evaluation order through `ReorderArgs`. An object initializer then assigns to that object |
| Get / init | `p.Name`. `init` occurs only in construction and `with` |
| `with` | `(t = PersonDto__copy(p), t.Age = 37, t)`. A null receiver throws |
| `==`, `!=`, `Equals(T)` | `equals` helper or its negation. A null receiver of `Equals` must still throw |
| `Equals(object)` on a receiver whose static type is the record | Same helper. Structural, because the runtime type cannot be checked |
| `GetHashCode` | Constant `0`. Valid but poorly distributed; `Object.GetHashCode` already returns 0 [C: `Sources/Framework/mscorlib/Object.cs:53`] |
| `ToString` | Static helper, later slice: `PersonDto { Name = Ada, Age = 36 }` |
| `Deconstruct` | Static helper or direct assignments, later slice |

Redirect calls by the static type of the receiver, before virtual dispatch in
`Expr/MethodCallExpressionConverter.cs:109-220`. The method reference may name `Object.GetHashCode` or
`Object.ToString` instead of the record's member [I].

**Static helpers:** `copy` and `equals`; later `toString` and possibly `deconstruct`.

**Dropped:** `<Clone>$`, copy constructor, `EqualityContract`, `PrintMembers`, backing fields, interface and
virtual slots, and Roslyn's equality bodies. Those bodies call `EqualityComparer<T>.Default` per field
[C: `roslyn/src/Compilers/CSharp/Portable/Compiler/MethodBodySynthesizer.Lowered.cs:398-441`] and compare
`EqualityContract`, which these objects cannot support.

### Rejected shapes

Report these in stage 1, beside `GetUnsupportedSyntax` (`Csc/Csc.cs:347-349`), so errors have source
locations. `JsonRecordDiagnostics` in `NScript.Csc.Lib` does this with the code `NSC0171`. The converter checks
the shape again at the first use of a record, because a referenced DLL may have been built without that step.
Its errors name the record and the member but have no source location. It reads the IL, because C# lets anyone put
`[CompilerGenerated]` on a member: the constructor must store each parameter in its own property and do nothing
else, and the accessors, the copy constructor, the typed `Equals`, `GetHashCode` and `EqualityContract` must be
the generated ones. Both stages accept only the framework's own attributes and `IEquatable<T>`, not types of the
same name in another assembly. Prefix every message with
`[JsonType] record '{0}'`.

| Case | Diagnostic text |
| --- | --- |
| Inheritance, on the base or the derived record | `cannot use inheritance; plain JSON objects have no runtime type. Declare all properties on one record.` |
| Custom `Equals`, `GetHashCode`, `ToString`, `PrintMembers`, `EqualityContract` or copy constructor | `cannot define '{1}'; its record members are generated from its JSON properties.` |
| Other virtual or abstract member | `cannot declare virtual or abstract member '{1}'.` |
| Record struct | `must be a record class; record structs are not supported.` |
| Generic record | `cannot be generic; type arguments are not available on plain JSON objects.` |
| Nominal record, extra constructor, extra field or computed property | `supports only positional properties in this version; remove '{1}'.` |
| Unsupported property type | `cannot use type '{2}' for property '{1}'. Supported types are string, bool, int, double, enums and their nullable forms.` |
| Duplicate key, key that is not a JS identifier (it is written without quotes), or reserved key (`importedExtension`, `toJSON`, `__proto__`; `toString` and `toLocaleString`, which would hide the functions that a call through `object` needs) | `has invalid or duplicate JSON key '{1}'.` |
| Conversion to an interface, or the record as a type argument whose parameter has an interface constraint: the object has no interface methods. An unconstrained `T` is accepted and compares by reference | `does not support '{1}' yet.` |
| `ToString`, `Deconstruct` or string conversion, until supported | `does not support '{1}' yet.` |

The conversion check follows at most 8 levels of nested generic types and 1,000 conversions, nearest first.
Without these limits, valid types that implement interfaces of themselves could crash or stall the compiler.
A use beyond them is not reported.

`with` on any record struct already throws `NotImplementedException` [C: `Bond:1242-1247`]. Inheritance and
record structs can be reconsidered later. Custom virtual overrides should stay rejected.

### Delivery slices and acceptance scenarios

#### Slice 1: flat positional record, end to end

Non-generic record classes with the scalar types above: construction, reads, `with`, `==`, `!=`, `Equals`
and constant hash code. Everything else gets a diagnostic.

| Input | Expected |
| --- | --- |
| `Json.Stringify(new PersonDto("Ada", 36))` | `{"Name":"Ada","Age":36}`, minified or not |
| `new PersonDto(Age: F(), Name: G())` | `F` runs before `G`; both values correct |
| `new PersonDto("Ada", 36) { Age = 37 }` | `{"Name":"Ada","Age":37}` |
| `p with { Age = 37 }` | New object with `Name` kept; `p.Age` stays 36 |
| Two equal records, one built and one parsed | `==` true; `!=` false; equal hash codes |
| Different `Age`; record and null; null and null | `false`; `false`; `true` |
| Parsed `{"Name":"Ada"}` compared with `("Ada", 0)` | `false` |
| Parsed `{"Name":null,"Age":1}` compared with `{"Age":1}` | `true` |
| Parsed object with `"X":9`, then `with { Age = 2 }` | Result has no `X` |
| Two equal records compared through `object` | `false`; reference equality |
| Same record without `[JsonType]` | Output unchanged; still a class |
| `[JsonType] record B(int X) : A(X)` | Inheritance diagnostic at the declaration |

#### Slice 2: usability

| Input | Expected |
| --- | --- |
| `[property: ScriptName("name")] string Name` | JSON key is `name` everywhere |
| `var (n, a) = p` | `n == "Ada"`, `a == 36` |
| `p.ToString()` and `$"{p}"` | `PersonDto { Name = Ada, Age = 36 }` |
| Nominal `new Settings { Theme = "dark" }` with an `int Size` | `{"Theme":"dark","Size":0}` |

#### Slice 3: nested values and collections

| Input | Expected |
| --- | --- |
| Two records with equal nested records | `true` |
| Same array instance in both | `true` |
| Different arrays with equal contents | `false` |
| Read `Tags`, then `with`, then stringify | Correct JSON; no `importedExtension`; no shared wrapper cache |

#### Slice 4: generic boundaries

| Input | Expected |
| --- | --- |
| `EqualityComparer<PersonDto>.Default.Equals(a, b)` with equal fields | `true`, through static specialization of the closed type |
| `Same<T>(T a, T b)` using the default comparer | Reference equality, documented, with a warning where detectable |

A `Dictionary` with a custom comparer is out of scope. `Dictionary.cs` has no `IEqualityComparer` support [C].

## Consequences

Positive:

- C# records can describe JSON payloads with no conversion step.
- Built and parsed objects compare equal by field.
- Wrong shapes fail at build time instead of losing data.

Negative:

- The compiler has a second record lowering to maintain.
- Converting a `[JsonType]` class to a record changes its wire format unless names are explicit.
- Unknown server fields are lost by `with`.
- A constant hash code is poorly distributed.

### Hazards

- **Missing fields.** No constructor or default runs after `JSON.parse`. A missing `Age` is `undefined`
  although C# says `int`. It must not equal `0`. Validation should be a separate explicit API.
- **Inherited names.** Every object inherits `constructor`, `hasOwnProperty` and `valueOf`. The `copy` and
  `equals` helpers read own keys only, through `Object.prototype.hasOwnProperty.call`, because the object's own
  `hasOwnProperty` can be data. A plain read of such a key that the JSON left out still gives the inherited function.
- **Extra fields.** Kept on the parsed object, ignored by `==`, dropped by `with`.
- **`undefined` and `null`.** Equal in `==`. `JSON.stringify` still omits `undefined` keys and writes `null` ones.
- **Nested records.** Call the nested type's `equals` helper statically. `with` is shallow, as in C#. Cyclic
  objects can recurse without end.
- **Arrays and lists.** Record equality compares references, not contents. Compare raw JS arrays, because
  wrappers are created per object.
- **`importedExtension`.** Never copy it. Sharing it would let one object's setter change another's cached
  value. Its function also breaks IndexedDB cloning, which
  `Sources/Framework/Sunlight.Framework.Data/WebStore/WebStoreTable.cs:23-34` works around [C].
- **Dates.** JSON gives strings, not `DateTime`. Reject such types until converters exist.
- **Minified names.** Keys must be fixed identifiers. Helper names may be minified. Test with minification on.
- **`object` and generic `T`.** `Object.Equals<T>` uses `===` for non-value types
  [C: `Sources/Framework/mscorlib/Object.cs:37-40`]. The default comparer calls `x.Equals(y)` virtually
  [C: `DefaultEquality.AreEqual` in `Sources/Framework/mscorlib/Collections/Generic/EqualityComparer.cs`].
  For a plain object that should reach `Object.Equals`, a reference comparison [I]. An ordinary record that
  holds a `[JsonType]` record is affected too.

## References

- [ADR 0010](./0010-model-native-javascript-types-through-attributed-clr-facades.md): the attributed facades this extends
- [ADR 0002](./0002-maintain-a-minimal-roslyn-fork-for-nscript-hooks.md): why the Roslyn fork stays unchanged
- [ADR 0023](./0023-devirtualize-non-virtual-methods-and-inline-trivial-accessors.md): existing static-call lowering
- [`docs/interop/json-and-imported-types.md`](../interop/json-and-imported-types.md): user guide to correct with this work
- [`docs/adr/README.md`](./README.md): the index, which lists this record
- Issue #201: non-private fields on `[JsonType]`
