# C# 9 – 13 feature support status (NScript)

> **Audience:** App authors and contributors deciding whether a given C# 9–13
> feature compiles cleanly through the NScript toolchain.
>
> **Companion:** [`limitations.md`](./limitations.md) is the
> consumer-facing summary; this file is the validated, per-feature breakdown
> with empirical evidence and follow-up references.

## TL;DR

NScript was historically pinned at C# 8 syntax (`<LangVersion>8.0</LangVersion>`
in both `Sources/Framework/Directory.Build.props` and
`Test/Framework/Directory.build.props`). Issue #47 lifts that pin to
**`<LangVersion>13</LangVersion>`** and lands per-version fixture suites that
empirically confirm what is *transparent* (Roslyn lowers to bound nodes the
existing Stage-1 visitor already handles) versus what still needs implementation
work in the compiler pipeline.

Issue #117 raises the pin to **`<LangVersion>14</LangVersion>`**. See the
C# 14 table below. The framework and demo-app JS was byte-identical before
and after the bump.

Phase status (all under issue #47):

- ~~Phase B (lift the LangVersion pin)~~ ✅ landed.
- ~~Phase C (relational / logical / negated pattern family)~~ ✅ landed (PR #56). Property and extended-property patterns (`{ A.B: ... }`) and list/slice patterns (`[1, .. var rest]`) landed under issue #73 — see the C# 10 and C# 11 tables below.
- ~~Phase D (records / `with` / `init`)~~ ✅ landed.
- ~~Phase E (collection expressions — `T[]` literal-only)~~ ✅ landed.
- ~~Phase F1 (collection-expression spread sources for `T[]`)~~ ✅ merged (PR #59).
- ~~Phase F2 (primary constructors on plain classes)~~ ✅ merged (PR #62).
- ~~Phase F3 (`required` members metadata)~~ ✅ merged (PR #60).
- ~~Phase F4 (`List<T>` targets + List/array spread bridges)~~ ✅ merged (PR #64).
- ~~Phase F5 (BCL interface targets + `IEnumerable<T>` spread sources)~~ ✅ merged (PR #65).
- ~~Phase F6 (C# 8 indices/ranges back-fill + sub-spread closure; `[CollectionBuilder]` reclassified Non-Goal)~~ ✅ merged (PR #66).
- ~~Phase G (docs sweep + cheap ⚠️ Untested promotions)~~ ✅ merged (PR #67).
- **WI-63 (V8 runtime/execution coverage for the unblocked Phase C/F2/F-runtime waves) — this PR.**

Parallel non-gating work outside #47 itself:

- Sub-issue [#63](https://github.com/achieveai/NScript/issues/63) — V8 / runtime execution coverage for the compile-only fixtures landed under Phases D/E/F.
- Follow-up issues for residual gaps: `BoundAstToAstBase` partial-class extraction; `[CallerArgumentExpression]` BCL facade; generic-attribute `SymbolSerializer` audit. Filed against #47 as needed when demand surfaces.

## How a feature lands in the "Supported" column

A feature is moved to **Supported** only when ALL of the following hold:

1. There is a fixture in `Test/Framework/RealScript/LangNFeatures.cs` (where
   *N* matches the C# version that introduced the syntax).
2. The fixture compiles through the NScript csc *without* raising
   `NotImplementedException` from `BoundAstToAstBase` or any downstream visitor.
3. The whole `RealScript.csproj` (and `RealScript.Debug.csproj`) build cleanly
   with `<LangVersion>13</LangVersion>` so the bound tree is processed alongside
   real consumer code.

A feature is **Needs implementation** if it parses but fails any of the
above; **Out of scope** if it depends on a CLR primitive NScript explicitly
does not target (e.g. `Span<T>`, function pointers, `ref` lifetimes — see the
issue's Non-Goals list).

## Pipeline seams

Every new C# language feature must thread through three seams:

1. **Stage 1 visitor** — `Sources/Compiler/NScript.Csc.Lib/BoundAstToAstBase.cs`.
   ~95 unimplemented bound-node overrides today. Pattern coverage stops at
   constant / declaration / discard.
2. **Serialisation contract** —
   `Sources/Compiler/JsCsc.Lib/Serialization/ProtoBufSerialization.cs`.
   Only constant / declaration / discard pattern proto types are declared.
   ProtoBuf tag numbers are append-only — a tag block (200–250) is reserved
   for the C# 9–13 work.
3. **Stage 2 converter** —
   `Sources/Compiler/NScript.Converter/ExpressionsConverter/IsPatternConverter.cs`
   and `SwitchExpressionConverter.cs` both delegate pattern lowering to the
   shared `PatternMatcher.LowerToCondition`. Pattern shapes that are not yet
   supported surface a clear `NotImplementedException` pointing back at this
   document.

If a feature lowers entirely into nodes already handled by all three seams it
is *transparent*; otherwise it is a planned phase.

## C# 9 (2020)

| Feature | Status | Notes |
|---|---|---|
| Records (class) | ✅ Supported | `IsRecord` flows through `TypeSpecSer` (and `GenericInstanceTypeSer`). Roslyn generates the record members (`Equals`, `GetHashCode`, `ToString`, `<Clone>$`, `Deconstruct`, `==`) already lowered, after the point where NScript captures method bodies, so `SerializationHelper.AddRecordMembers` generates them again and serializes them. Run in V8 by `RecordExecutionTests.cs`: `with`, equality, hash codes, `ToString`, `Deconstruct`, inheritance. `CrossAssemblyRecordTests.cs` runs records that are used and inherited from another DLL. **Differences from .NET:** hash codes have different values, because they combine as `(hash * 31 + next) \| 0` (JS numbers do not wrap on overflow); `ToString` prints a `bool` as `true` / `false`; a member that is a plain struct or a tuple compares unequal ([limitations](limitations.md#structs-do-not-have-value-semantics)). A positional record marked `[JsonType]` is a plain JS object with fewer features ([JSON records](../interop/json-and-imported-types.md#jsontype-records)); for any other record `JSON.stringify` writes its generated backing-field names. |
| `init` accessors | ✅ Supported (metadata) | `PropertySpecSer.IsInitOnly` (and `IsRequired`) is persisted from the Roslyn property symbol. JS codegen treats init-only as an ordinary setter — sufficient for object-initializer and `with` flows. Validated in `Lang9RecordTests.cs::InitOnlySetters`. Runtime enforcement of `init`/`required` is deferred to a follow-up. |
| `with` expressions | ✅ Supported | New `WithExpressionSer` (ProtoBuf tag 226) carries receiver + clone-method + initializers; Stage 1 `VisitWithExpression` and Stage 2 `ParseWithExpression` lower it onto the existing `InlinePropertyInitilizationExpression` shape. Validated in `Lang9RecordTests.cs::WithSingleMutation` / `WithMultiMutation` / `WithOnDerivedRecord`. |
| Top-level statements | ❌ Out of scope | Conflicts with the `[EntryPoint]` model; explicit non-goal. |
| Target-typed `new()` | ✅ Supported | `ConversionKind.ObjectCreation` is now in `VisitConversion`'s pass-through cluster (alongside `Deconstruction`/`SwitchExpression`/`CollectionExpression`), forwarding to the inner `BoundObjectCreationExpression` so the ordinary constructor pipeline emits the constructed instance. Validated in `Lang9Features.cs::TargetTypedNew*` (parameterless, with-initializer, with-args, as-return) and runtime-gated by `Lang9FeatureExecutionTests` (V8 execution snapshot — asserts field/ctor values across all four shapes). |
| Pattern matching — relational `<`, `<=` | ✅ Supported | Visited by `VisitRelationalPattern`; serialised under ProtoBuf tag 223. Lowered to a JS binary expression via `PatternMatcher.LowerToCondition`. Works in both `is` patterns and `switch` arm dispatch (matched before `BoundConstantPattern` because it inherits from it). Runtime-gated by `Lang9PatternExecutionTests` (V8 execution snapshot — covers `is` and switch-arm dispatch). |
| Pattern matching — logical `and`/`or`/`not` | ✅ Supported | `BoundBinaryPattern` (tag 224) lowers to `&&` / `\|\|`; `BoundNegatedPattern` (tag 225) lowers to `!`. Implemented recursively over `PatternMatcher`. A `when` clause works on these arms too. Runtime-gated by `Lang9PatternExecutionTests` (V8 execution snapshot). |
| Pattern matching — type pattern (without var) | ✅ Supported | `string => ...` and `o is A or B` are declaration patterns that bind nothing (`VisitTypePattern`). Declaration patterns in `is` form (`d is Derived`) and inside `switch`-expression arms (`o switch { string s => ..., int i => ..., }`) both lower through `PatternMatcher.LowerDeclarationPattern`. The arm-local's `ScopeDesignatorOpt` is the arm syntax itself, which is not a block scope; `BoundAstToAstBase.GetLocalVariable` walks the syntactic chain up to the nearest enclosing scope on `scopeBlockStack`, hoisting the local to its natural JS binding site for the inline `(local = AsType(T, scrutinee)) != null` test. Runtime-gated by `Lang9PatternExecutionTests` (V8 execution snapshot — covers `is`-form against a base/derived hierarchy and switch-arm declaration-pattern dispatch via `TestSwitchDeclarationArm`). |
| Discard parameters in lambdas | ✅ Supported | Validated in `Lang9Features.cs::LambdaDiscardParameters`. Roslyn binds `(_, _)` as ordinary lambda parameters. |
| Static anonymous functions / lambdas | ✅ Supported | Validated in `Lang9Features.cs::StaticLambdas`. The `static` keyword forbids captures but emits an ordinary lambda bound node. |
| Function pointers (`delegate*`) | ❌ Out of scope | Issue #47 Non-Goals — depends on calling-convention metadata absent from JS. |
| `nint` / `nuint` | ❌ Out of scope | Issue #47 Non-Goals — no native pointer width on JS. |
| Covariant return types | ❌ Out of scope | Empirically reproduced: Roslyn rejects with `CS8830` because the `netstandard2.1` target lacks `RuntimeFeature.CovariantReturnsOfClasses`. |
| Source generators | ❌ Out of scope | NScript drives compilation via `NScript.Csc.Lib` directly; generator hosting is not wired in. |
| Module initializers | ✅ Supported | `[ModuleInitializer]` BCL facade lives in NScript's `mscorlib` (`System.Runtime.CompilerServices.ModuleInitializerAttribute`); `Builder.cs` collects every static / parameterless / void method carrying the attribute in stable declaration order and emits invocations directly before the entry-point call. Validated by `Lang9FeatureExecutionTests` (V8 execution snapshot — asserts initializer ran before `Main` and that ordering across two tracker types is deterministic). |
| Extended `partial` methods | ✅ Supported | Already worked under C# 8; no new bound-tree shape. |
| `static` local function modifier | ✅ Supported | Validated in `Lang9Features.cs::LocalFunctionWithStaticModifier`. Pre-existing C# 8 path. |

## C# 10 (2021)

| Feature | Status | Notes |
|---|---|---|
| File-scoped namespaces | ✅ Supported | Validated by `Lang10Features.cs`, `Lang11Features.cs`, `Lang12Features.cs`, `Lang13Features.cs` all using the syntax. Lowers to the same bound tree as a braced namespace. |
| Global usings | ✅ Supported | Validated by `Lang10GlobalUsingTests.cs::UsesGloballyImportedText` together with the project-level `GlobalUsings.cs` directive (`global using System.Text;`). The bound tree sees the fully-qualified `System.Text.StringBuilder` reference after symbol resolution; `global using` is purely a symbol-resolution concern, no new Stage 1 shape reaches `BoundAstToAstBase`. |
| `record struct` | ⚠️ Partial | The `IsRecord` metadata flag flows through the same path as record classes. Construction, member access, equality, `GetHashCode`, `ToString` and `Deconstruct` work, and `RecordExecutionTests.cs` runs them in V8. **Caveat:** Roslyn does not synthesise a `<Clone>$` method for record structs (the struct copy happens at IL level), so a `with` expression on a record struct currently raises a clear `NotImplementedException` from `BondToAst.ParseWithExpression` rather than emitting nonsense JS. Closing this gap requires routing struct `with` through NScript's struct codegen (which today does not preserve value-copy semantics on assignment). Tracked as a follow-up to issue #47. The compile-only fixture `Lang9RecordTests.cs::RecordStructWith` exists to flag any future regression in the diagnostic. |
| Mixed deconstruction declaration & assignment | ✅ Supported | Validated in `Lang10Features.cs::MixedDeconstructionAssignment`. |
| Constant interpolated strings | ✅ Supported | Emitted as the folded literal. Validated in `StringInterpolationTests.cs`. |
| Extended property patterns (`{ A.B: ... }`) | ✅ Supported | Issue #73. Roslyn binds `{ A.B: p }` as a `BoundRecursivePattern` whose member has a receiver chain; Stage 1 `VisitRecursivePattern` writes it as `{ A: { B: p } }` (C# spec meaning, so a null `A` fails the match and never throws). New `RecursivePattern` (Pattern ProtoBuf tag 226) holds an optional type test (`T { ... }`), an optional variable, a null-test flag and `(Access, Pattern)` pairs; each `Access` is an ordinary property/field read (or extension-property call) off a `PatternInputExpression` placeholder (ExpressionSer tag 231), so member renaming, accessor inlining and interface dispatch reuse the existing converters. Stage 2 `PatternMatcher.LowerToCondition` emits `x != null && x.a === 1 && (t = x.b, ...)`; each subpattern reads its member once (two subpatterns on one member read it twice, which C# allows); a discard (`{ A: _ }`) reads nothing. Plain C# 8 property patterns (`{ X: 1 }`, `{ }`, `T { X: 1 } v`) ride the same node. Positional patterns (`(1, 2)`, `Point(1, 2)`, ITuple) stay build error `NSC0170`. Compile fixture `Lang10Features.cs::ExtendedPropertyPattern`; runtime-gated by `Lang10PatternExecutionTests` (V8 snapshot, expected output taken from .NET: nested hops, null on an intermediate hop, type + property + designation, `{ }` / `not { }`, captures inside, switch arms and `case` labels with `when`, getters and scrutinee read once, struct / boxed struct / `int?` inputs, a struct reached through `and` (`o is Point and { X: 1 }` and `o is Point and { } p`, read from and bound to the unboxed value), `T?` tested as `T` (`np is Point { X: 1 }`, a null test as in Roslyn), a `?:` of `T` with `T?` or with `throw`, interface inputs and interface type tests, generic members, `object` members against boxed constants, `or` / `not` combinations, and `bool b = p is { N: var n }` giving a real `true`). |
| Lambda natural type (via `var`) | ✅ Supported | Validated in `Lang10Features.cs::NaturalLambdaType`. Roslyn synthesises the delegate type at bind time. |
| Lambda explicit return type | ✅ Supported | Validated in `Lang10Features.cs::LambdaExplicitReturnType` via `int (int a) => a + 1;`. Roslyn carries the explicit return-type symbol on the anonymous function shape. |
| Lambda attributes | ✅ Supported | Validated in `Lang10Features.cs::LambdaWithAttribute`. Exercises both attribute-on-lambda (`[LambdaMarker("inc")] (int x) => x + 1`) and attribute-on-lambda-parameter (`([LambdaMarker("p")] int x) => x * 2`) shapes. The attribute lives on the synthesised lambda method symbol's metadata; the bound tree shape is the same `BoundLambda` as an unattributed lambda. |
| Caller argument expression | ✅ Supported | Validated in `Lang10Features.cs::CallerArgumentExpression`. The BCL facade `System.Runtime.CompilerServices.CallerArgumentExpressionAttribute` lives in NScript's `mscorlib` so Roslyn binds the attribute; Roslyn folds the captured argument expression to a literal `string` default at every call site at bind time, so the bound tree at the callee is identical to an ordinary optional `string` parameter and the wire-through is transparent for Stage 1 / Stage 2. No runtime check is emitted (Roslyn already folded the value); this matches NScript's "compile-time strict, runtime permissive" precedent. |
| Parameterless struct constructors | ✅ Supported | Validated in `Lang10Features.cs::ParameterlessStructConstructor` via `public struct S { public S() { X = 7; } }`. Roslyn lowers an explicit parameterless struct ctor to an ordinary `BoundConstructor` shape; the F2 record-struct work already exercised the surrounding struct codegen path. |
| `ParenthesizedPattern` | ✅ | Validated in `Lang10Features.cs::ParenthesizedConstantPattern`. Lowers to the inner pattern at bind time. `object o = 5; o is (5)` is `true`: a number, bool or char constant on a value that can hold a box matches a raw JS value or a box of its own type, so a boxed `int` 7 misses `(ushort)7` (PR #172; WI-63 found it `false`; [ADR 0026](../adr/0026-lower-csharp-patterns-via-shared-patternmatcher.md)). An enum constant matches a box of its own enum only, as in .NET: a boxed `int` 1 misses `E.One`, and a boxed `E.One` misses `1` (N27). Not .NET (JS interop): a raw JS number, as JSON gives, also matches an equal constant of any number or enum type. A `switch` statement's `case` labels match the same way. A library compiled before PR #172 has no type mark on its constants, so it keeps the old rule: a constant never matches a box (a boxed `int` 1 is not `1`, and not `E.One`); recompile it. |

## C# 11 (2022)

| Feature | Status | Notes |
|---|---|---|
| Raw string literals (`"""…"""`) | ✅ Supported | Validated in `Lang11Features.cs::RawStrings`. Roslyn folds to ordinary `string` constants at parse time. |
| `nameof(parameter)` in attributes referencing enclosing method parameters | ✅ Supported | Validated in `Lang11Features.cs::NameOfParameterInAttribute` via `[Obsolete("..." + nameof(value))]` on a method whose parameter is `value`. Roslyn resolves the parameter symbol at attribute-bind time and folds to a constant string. |
| File-local types (`file class`) | ✅ Supported | Validated in `Lang11Features.cs::UseFileLocalHelper` + `FileLocalHelper`. Bound tree sees an ordinary class with a mangled metadata name. |
| Required members (`required`) | ✅ Supported (metadata) | `IsRequired` is persisted on `PropertySpecSer` / `FieldSpecSer` (shipped under the records slice). The BCL attribute facades — `System.Runtime.CompilerServices.RequiredMemberAttribute`, `System.Runtime.CompilerServices.CompilerFeatureRequiredAttribute`, `System.Diagnostics.CodeAnalysis.SetsRequiredMembersAttribute` — live in NScript's `mscorlib` so Roslyn binds the C# 11 syntax. Validated in `Lang11Features.cs::Lang11RequiredTests` (init-only properties, fields, derived members, `[SetsRequiredMembers]`). NScript follows the NRT / `init` precedent here: `required` is **compile-time strict, runtime permissive** — Roslyn enforces it at every consumer call site (CS9035 if a required member is missing from an initializer), but no runtime check is emitted. |
| Generic attributes | ✅ Supported | Validated in `Lang11GenericAttributeTests.cs` — defines `MarkerAttribute<T> : Attribute` and exercises generic-attribute applications with concrete reference (`[Marker<string>]`), value (`[Marker<int>]`), user-defined (`[Marker<TargetedClass>]`), and BCL primitive (`[Marker<long>]`) type arguments across class, method, and property targets, plus both parameterised and parameterless ctor overloads. Empirical-probe audit (see issue #72): `SymbolSerializer` already emits `GenericInstanceTypeSer` for any `NamedTypeSymbol` with `Arity > 0` (`SymbolSerializer.cs:257-278`), and Cecil reads `CustomAttribute.AttributeType` as `GenericInstanceType` for the consumer side — no bespoke serializer work was needed. Sibling-file layout follows the `Lang9RecordTests.cs` precedent (file is NOT in `TestResources.cs`'s explicit Roslyn-driven list; MSBuild's `Sources/Framework` glob exercises it end-to-end). |
| Auto-default of struct fields | ✅ Supported | Validated in `Lang11Features.cs::StructAutoDefault`. The auto-default prologue is part of Roslyn's lowering — bound tree shape unchanged. |
| List patterns (`[1, 2, ..]`) and slice patterns (`..`, `.. var rest`) | ✅ Supported | Issue #73. Stage 1 `VisitListPattern` writes `[p0, p1, .., q] v` as the same `RecursivePattern` as a property pattern: `{ Length: n (>= n with a slice), [0]: p0, [1]: p1, [Length - 1]: q, slice: s } v`, using the `Length`/`Count` and indexer Roslyn bound, so no new serialization tags. Elements are read with an `int` index (`t[0]`, `t[t.length - 1]`), on arrays, strings and types with an `int` indexer (`List<T>`, `IList<T>`, `NativeArray<T>`). A slice with a sub-pattern is `RuntimeHelpers.GetSubArray` on an array and `Substring` on a string. Build error `NSC0170` (never wrong code) for: a type whose only indexer takes `System.Index`, and a slice capture on any other type, such as `NativeArray<T>`, whose `Slice(int, int)` is JS `slice(start, end)`. `List<T>` slice captures are a Roslyn error (the facade has no `Slice`). Compile fixture `Lang11Features.cs::ListPatterns`; NSC0170 cases in `UnsupportedPatternTests`; runtime-gated by `Lang11ListPatternExecutionTests` (V8 snapshot, expected output taken from .NET: exact length, `..` with and without capture, empty slice, from-end elements, nested relational / `or` / `not` / list / property sub-patterns, jagged arrays, a slice of a class array, mismatches, null and empty inputs, `List<T>` / `IList<T>` / string inputs, switch arms and `case` labels, designations, the scrutinee read once, string slices, `object[]` elements against boxed constants). |
| Newlines in interpolation holes | ✅ Supported | Validated in `StringInterpolationTests.cs::Shapes`. |
| UTF-8 string literals (`"…"u8`) | ❌ Out of scope | Issue #47 Non-Goals — depends on `ReadOnlySpan<byte>`. |
| Extended `nameof` for type parameters | ✅ Supported | Validated in `Lang11Features.cs::NameOfTypeParameter<T>` via `nameof(T)`. Roslyn folds the type-parameter name to a constant string at bind time. |
| `ref` fields, `ref struct` improvements | ❌ Out of scope | Issue #47 Non-Goals. |
| Static abstract interface members | ❌ Out of scope | Issue #47 Non-Goals. |

## C# 12 (2023)

| Feature | Status | Notes |
|---|---|---|
| Collection expressions (`[1, 2, 3]`) | ✅ Supported (Phase F6) | Phase E supports `T[]` targets with literal-only inputs (emitted as `InlineArrayInitialization`). Phase F1 added `T[]`-to-`T[]` spreads via `ArrayWithSpreadsInitialization` (`[].concat(...)` through `ArrayG<T>`) plus the discriminated `CollectionExpressionElementSer` proto hierarchy (tags 228 / 229 / 230). **Phase F4** extends coverage to `List<T>` direct targets — both literal-only and with spread sources whose static type is `List<T>` or `T[]` — by reusing the existing `NewCollectionInitializerExpression` (proto tag 212) lowering: a synthesised `new List<T>()` followed by `Add(...)`/`AddRange(src)` calls. Phase F4 also enables `List<T>` spread sources into `T[]` targets via a synthesised `List<T>.ToArray()` bridge so the F1 array-source converter handles both shapes. **Phase F5** covers the five list-shaped BCL interface targets (`IEnumerable<T>`, `IList<T>`, `IReadOnlyList<T>`, `ICollection<T>`, `IReadOnlyCollection<T>`) — all collapse to the same Phase F4 `List<T>` lowering. Phase F5 also adds `IEnumerable<T>` spread sources for both `T[]` and `List<T>` targets via the existing `AddRange(IEnumerable<T>)` overload (List target) or a synthesised `new List<T>(); AddRange(src); ToArray()` bridge (array target). **Phase F6** completes the F-track: indices/ranges back-fill (see C# 8 row in `limitations.md`) lights up element-position sub-spreads like `[..src[1..3]]` transparently because `arr[1..3]` lowers to a `RuntimeHelpers.GetSubArray<T>(...)` call which then flows through F1's array-source converter. Validated in `Lang12CollectionExpressionTests.cs`. **Non-Goals** (will not be supported): `[CollectionBuilder]`-attributed user types depend on `Span<T>`/`ReadOnlySpan<T>` (the builder method's `static T CreateCollection(ReadOnlySpan<T> values)` signature uses a ref struct that has no JS runtime semantics); `Span<T>` / `ReadOnlySpan<T>` targets and `params Span<T>`. See `docs/language/limitations.md`. |
| Spread `..` element | ✅ Supported (Phase F6) | `T[]`-to-`T[]` spreads ship in Phase F1 (`SpreadElementSer` proto tag 230, `ArrayWithSpreadsConverter` lowers to `[].concat(...)` through `ArrayG<T>`). Phase F4 extends spread coverage to `List<T>` sources (into both `T[]` and `List<T>` targets) and `T[]` sources into `List<T>` targets, lowered through the existing `NewCollectionInitializerExpression` path with `Add`/`AddRange` calls and a synthesised `ToArray()` bridge for the `List`→array shape. **Phase F5** adds `IEnumerable<T>` spread sources into both `T[]` and `List<T>` targets via the existing `AddRange(IEnumerable<T>)` overload (List target) or a synthesised `new List<T>(); AddRange(src); ToArray()` bridge (array target). **Phase F6** unblocks index/range sub-spreads (`[..src[1..3]]`) transparently: the C# 8 `arr[1..3]` lowers to a `RuntimeHelpers.GetSubArray<T>(...)` call whose static return type is `T[]`, and the existing F1 array-source converter handles the result. Source-level fixtures live in `Lang12CollectionExpressionTests.cs`. |
| Primary constructors on classes | ⚠️ Compile-only (runtime gap on captured-param read from non-ctor method bodies) | Validated in `Lang12Features.cs::Lang12PrimaryCtorTests` via `PrimaryCtorOnClass`, `PrimaryCtorWithBaseCall`, and `PrimaryCtorMultipleParams`. Roslyn synthesises private backing fields for captured parameters; the constructor body's reference is rewritten at bind time, but reads from a sibling method body (e.g. `Counter.Reset()`'s `_count = initial`) surface a `BoundParameterReference` to the primary-ctor parameter that the Stage 2 deserializer (`BondToAst.ParseArgumentVariable`) cannot resolve — `InvalidOperationException` at convert time. Discovered by WI-63 attempting end-to-end V8 execution of the existing F2 fixtures. The compile-time path (records → `BoundFieldAccess` on the synthesised property) continues to be exercised via `Lang9RecordTests.cs`. No V8 snapshot is emitted under #63 for the F2 fixtures until the visitor lowers captured-parameter reads from non-ctor method bodies. Deferred to a follow-up under #47. |
| `using` alias for any type | ✅ Supported | Validated in `Lang12Features.cs::AliasAnyType` using **tuple-syntax** (`using Pair = (int X, int Y);`) and **array-syntax** (`using Numbers = int[];`) aliases — the C# 12 grammar additions. Aliases are resolved at symbol resolution; bound tree sees the underlying type. Closed generic aliases (legal since C# 1.0) are not exercised here. |
| Default lambda parameter values | ✅ Supported | Validated by `Lang12LambdaDefaultTests.cs::LambdaDefaultParameter` via `Func<int, int> f = (int x = 5) => x + 1;`. The default value is recorded on the lambda's parameter symbol and folded at the call site by Roslyn; the lambda body sees an ordinary `BoundParameter` access. Explicit-argument call site only (`f(7)`) — `Func<int,int>` requires one argument, so the parameterless `f()` form does not bind. |
| Inline arrays | ❌ Out of scope | Issue #47 Non-Goals. |
| `ref readonly` parameters | ❌ Out of scope | Issue #47 Non-Goals. |
| `Experimental` attribute | ✅ Supported | Pure attribute metadata; transparent. |
| Interceptors | ❌ Out of scope | Source-generator-based; depends on generator hosting. |

## C# 13 (2024)

| Feature | Status | Notes |
|---|---|---|
| Escape sequence `\e` | ✅ Supported | Validated in `Lang13Features.cs::EscapeSequenceEsc`. Lex-time fold to `0x1B`. Runtime-gated by `Lang13ExecutionTests` (V8 execution snapshot — asserts the emitted code-unit value matches `0x1B`). |
| Method group natural type | ⚠️ Compile-only for C# 13 overload-pruning (runtime gap) | C# 10's single-overload natural type validated in `Lang10Features.cs::MethodGroupNaturalType`. C# 13's overload-pruning extension (constraint-failing generic candidates pruned during natural-type inference) validated in `Lang13Features.cs::MethodGroupOverloadPruning`. Both compile transparently — Roslyn finalises the delegate symbol at bind time. **Runtime gap surfaced by WI-63:** end-to-end V8 execution of `MethodGroupOverloadPruning` raises `ConverterLocationException: Can't access generic type (!!0) if they are ignored` — the constraint-pruned generic candidate is dead-code-eliminated yet a downstream type reference still resolves to its `!!0` type parameter. The C# 10 single-overload form remains runtime-clean; only the C# 13 pruning fixture is excluded from `Lang13ExecutionTests`. Deferred to a follow-up under #47. |
| `params` collections | ⚠️ Partial (runtime-clean for `List<T>` / `IEnumerable<T>`; compile-only for `IList<T>` / `ICollection<T>` / `IReadOnlyList<T>` / `IReadOnlyCollection<T>`) | `params T[]` continues to work via the existing path. **Phase F4** lights up `params List<T>` (rides the same `NewCollectionInitializerExpression` lowering as direct `List<T>` collection-expression targets); validated in `Lang13Features.cs::ParamsCollections`. `params IEnumerable<T>` is also runtime-clean (the foreach lowering against the underlying `List<T>` facade works). **Phase F5 BCL-interface targets (`IList<T>`/`ICollection<T>`/`IReadOnlyList<T>`/`IReadOnlyCollection<T>`) bind cleanly but have a runtime gap on member access:** `xs.Count` against an interface-typed receiver dispatches through the interface-suffixed getter slot (e.g. `V_get_Count_<suffix>`) at runtime, which the synthesised `List<T>` instance does not expose — V8 raises `TypeError`. Compile-only coverage retained in `Lang13Features.cs::ParamsCollectionsInterfaceCount_RuntimeGap`. `params Span<T>` / `params ReadOnlySpan<T>` are Non-Goals. Runtime-gated by `Lang13ExecutionTests` for the `params List<T>` and `params IEnumerable<T>` shapes (V8 execution snapshot — exercises the synthesised collection construction and `foreach` consumption at the call site). |
| `System.Threading.Lock` | ❌ Out of scope | Issue #47 Non-Goals — depends on the new BCL primitive that does not exist in NScript's `mscorlib`. |
| `field` keyword in property accessors (preview) | ✅ Supported in C# 14 | See the C# 14 table. |
| Implicit index access on initializers | ⚠️ Untested (Stage 1 gap surfaced) | Compile attempt under `<LangVersion>13</LangVersion>` of `new Buffer { Items = { [^1] = 0 } }` trips `SymbolSerializer.Serialize(TypeSymbol)` with `NotSupportedException` (`type.Kind` is neither `NamedType` nor `Array/Pointer/TypeParameter`) — the nested-initializer composition with `^N` produces a Stage 1 bound shape the serializer does not yet model. The standalone `arr[^1] = 0` form is already covered by `Lang8IndexRangeTests.cs`. Fixture deferred to sub-issue #73; a future Stage 1 audit can promote this row once the unsupported `TypeSymbol` shape is identified. |
| `partial` properties | ✅ Supported | Validated by `Lang13PartialPropertyTests.cs::RoundTripPartialProperty` via one *declaring* partial property and one *implementing* partial property across two `partial class` declarations in the same file. Roslyn merges the two halves into a single property symbol at bind time, so the bound tree sees an ordinary property — no new Stage 1 shape reaches `BoundAstToAstBase`. |

## C# 14 (2025)

Browser tests: `Test/Framework/Sunlight.Framework.Test/CSharp14Tests.cs` (QUnit, Framework suite).
Converter snapshots: `Lang14FeatureTests.cs` over `Test/Framework/RealScript/Lang14Features.cs`.

| Feature | Status | Notes |
|---|---|---|
| `field` keyword | ✅ Supported | Reads and writes the synthesized backing field. **Breaking:** inside an accessor, `field` no longer means a member named `field`. Write `this.field` for that. |
| Null-conditional assignment | ✅ Supported | `a?.b = x` and `a?.b += x`. The right side is skipped when `a` is null. |
| `nameof` on unbound generics | ✅ Supported | `nameof(List<>)` folds to `"List"` at compile time. |
| Modifiers on simple lambda parameters | ✅ Supported | `(s, out v) => ...` and `(ref x) => ...`. |
| Partial constructors and events | ✅ Supported | Roslyn merges the halves; the bound tree sees ordinary members. |
| Extension members | ✅ Supported (#115) | Properties, methods, static members, generic blocks, and operators. Each call targets Roslyn's static implementation method. `x.P += 1` and `x.P++` on an extension property become getter and setter calls, with `x` evaluated once. `r = x.P = v` yields `v`. Still a clear `NotSupportedException`: a narrowing type, like `x.P += 1` on a `byte` property. |
| User-defined compound assignment | ✅ Supported (#116) | Instance `operator +=` / `++` / `--`, plus the static fallbacks (`a = a + b`, `a = ++a`). Works as a value too: `r = a += 5` yields `a`, and postfix `m++` yields the old value. Each part of the target runs once and in C# order, via compiler temps: `Get().M += 1` calls `Get()` once, and a property getter counts as a side effect. Instance operators accept any target. Still a clear `NotSupportedException` for a static fallback: an operand that needs a conversion, or an indexer or other unusual target (`list[i] += 1` with only a static `operator +`). |
| First-class span | ❌ Not applicable | NScript's `mscorlib` has no `Span<T>`. |
| Named/optional args in expression trees | ❌ Not applicable | Any method call in an expression tree already fails (`CS0656`, `MethodBase.GetMethodFromHandle`). |

## Empirical evidence — failure modes encountered while writing fixtures

These were observed while iterating on Phase A; they are recorded here so future
contributors do not re-discover them and so the matrix above is grounded.

| Fixture under test | Failure | Root cause |
|---|---|---|
| `public override DerivedClass Make() => …` | `CS8830`: target runtime doesn't support covariant return types. | `netstandard2.1` doesn't surface `RuntimeFeature.CovariantReturnsOfClasses`. Out of scope. |

## Cross-links

- Issue [#47](https://github.com/achieveai/NScript/issues/47) — umbrella issue and phase plan.
- [`limitations.md`](./limitations.md) — consumer-facing summary of the supported surface area.
- [`csharp8-todos.md`](../../csharp8-todos.md) — open C# 8 items; a few rows here reference its open work.
- [ADR 0006](../adr/0006-standardize-the-compiler-pipeline-from-bound-csharp-to-javascript.md) — the two-stage pipeline this matrix lives on top of.
- [ADR 0002](../adr/0002-maintain-a-minimal-roslyn-fork-for-nscript-hooks.md) — the Roslyn fork that drives bound-tree shapes.
