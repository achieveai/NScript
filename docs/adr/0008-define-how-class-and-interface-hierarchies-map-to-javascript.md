# ADR 0008: Define How Class and Interface Hierarchies Map to JavaScript

- Status: Accepted
- Date: 2026-03-26
- Deciders: NScript maintainers
- Technical Area: JavaScript inheritance and interface semantics

## Context

ADR 0007 records the JavaScript runtime type model. The next decision is how NScript maps .NET class and interface hierarchies onto that model.

The converter already implements a concrete mapping strategy:

- inheritance order is resolved through [Sources/Compiler/NScript.Converter/DependencyBuilder/InheritanceDependencyBuilder.cs](../../Sources/Compiler/NScript.Converter/DependencyBuilder/InheritanceDependencyBuilder.cs)
- class prototype setup occurs in [Sources/Compiler/NScript.Converter/TypeSystemConverter/TypeConverter.cs](../../Sources/Compiler/NScript.Converter/TypeSystemConverter/TypeConverter.cs)
- reference-type registration passes parent type and implemented interfaces in [Sources/Compiler/NScript.Converter/TypeSystemConverter/ReferenceTypeConverter.cs](../../Sources/Compiler/NScript.Converter/TypeSystemConverter/ReferenceTypeConverter.cs)
- interface registration is intentionally lightweight in [Sources/Compiler/NScript.Converter/TypeSystemConverter/InterfaceTypeConverter.cs](../../Sources/Compiler/NScript.Converter/TypeSystemConverter/InterfaceTypeConverter.cs)
- runtime interface instance checks are implemented through `baseInterfaces` in [Sources/Framework/mscorlib/Type.cs](../../Sources/Framework/mscorlib/Type.cs)

This behavior is architectural because it decides what "inheritance" and "implements" mean at runtime in emitted JavaScript.

## Decision Drivers

- preserve familiar .NET class inheritance semantics where practical
- support interface membership checks at runtime
- keep emitted JavaScript compatible with the existing `System.Type` runtime logic
- avoid making interfaces depend on JavaScript prototype inheritance

## Options Considered

### Option 1: Use JavaScript prototype inheritance for classes and metadata-based membership for interfaces

Map class inheritance through constructor and prototype wiring, and represent interfaces as metadata relationships checked separately from prototype inheritance.

Pros:

- fits JavaScript's natural class and prototype model
- avoids pretending interfaces are concrete prototype carriers
- matches the current `System.Type.IsInstanceOfType` behavior

Cons:

- requires separate logic for class inheritance and interface membership
- interface metadata must be maintained correctly for assignability checks

### Option 2: Treat interfaces like prototype parents as well

Attempt to model interfaces in the same structural way as class prototype inheritance.

Pros:

- one apparent mechanism for all hierarchy relationships

Cons:

- does not fit JavaScript's single-prototype model well
- complicates or distorts .NET interface semantics
- does not match current runtime behavior

### Option 3: Use metadata-only relationships for both classes and interfaces

Avoid meaningful prototype inheritance and represent the full hierarchy only in metadata tables.

Pros:

- makes hierarchy queries uniform in one sense
- reduces reliance on prototype construction for inheritance setup

Cons:

- loses the advantages of JavaScript's prototype-based instance dispatch for classes
- would require redesigning current converter output

## Decision

NScript will map class and interface hierarchies to JavaScript using two complementary mechanisms:

- classes use constructor and prototype inheritance semantics
- interfaces use explicit runtime metadata and membership maps

The accepted class mapping is:

- a reference type may register an immediate `BaseType`
- if a non-extended, non-pseudo, non-`System.Object` base type exists, the derived type prototype is initialized from a new base-type instance
- the converter then assigns instance members and virtual mappings on the derived prototype
- class registration records both the immediate base type and the implemented interface list

The accepted interface mapping is:

- interfaces are registered as runtime type descriptors, not as concrete prototype parents
- interface converters do not emit prototype initializers or virtual initializers of their own
- implemented interfaces are recorded in type metadata and used later for runtime membership checks
- runtime interface checks are performed through the lazily built `baseInterfaces` map in `System.Type`, not by `instanceof`

## Runtime Membership Semantics

At runtime:

- non-interface `IsInstanceOfType` checks use JavaScript class identity semantics, specifically `instance instanceof this` or constructor equality
- interface `IsInstanceOfType` checks rely on the `baseInterfaces` metadata map associated with the instance constructor
- `baseInterfaces` is built by combining direct interfaces with inherited interfaces from the base type chain

This means NScript treats interface implementation as runtime metadata that is transitive through the class hierarchy, while class inheritance remains prototype-based.

## Ordering Semantics

NScript must continue to initialize hierarchy relationships in dependency order:

- base classes before derived classes
- base interfaces before types that depend on them

The existing dependency ordering in [Sources/Compiler/NScript.Converter/DependencyBuilder/InheritanceDependencyBuilder.cs](../../Sources/Compiler/NScript.Converter/DependencyBuilder/InheritanceDependencyBuilder.cs) is therefore part of the accepted hierarchy model.

## Non-Goals and Current Limits

- imported or pseudo-interface variants are not expanded by this ADR; current converter behavior still rejects unsupported imported-interface cases
- this ADR does not define virtual dispatch slot mapping in detail; that belongs in a later ADR focused on virtual and interface method dispatch

### Amendment — 2026-12-06: interface slots, variance and doubled interfaces (#175)

- An interface method's slot is named after the interface's generic definition, not its type arguments: `IEnumerable<Cat>` and `IEnumerable<Animal>` share one `V_GetEnumerator_` slot, suffixed with the type id of ``IEnumerable`1``. The name is a constant, so generic code no longer builds it at run time from a type argument's `typeId`. Variance only relates reference type arguments, so one JS function serves every variant view.
- `is`, `as`, casts and `Array.Copy` follow `out`/`in` variance (`RegisterVariantInterface` records it per type parameter) and array covariance. A match found by variance is cached on the source type, keyed by the target type object; a source keeps at most 64 settled targets: an outermost check past that starts the source's cache over, and a nested one keeps no result. A program that cycles through more than 64 targets of one source checks them again. An interface is matched by identity there, not by name: imported types may share one. A check that meets a pair it is already checking (`class C : I<I<C>>` with `interface I<in T>`, cast to `I<C>`) answers false there, as the CLR does; a false that leaned on it is cached only for the outermost check.
- A class that, with its base classes, implements one generic interface with two sets of type arguments (`C : IPair<int>, IPair<string>`) makes that interface "doubled". Every class that implements a doubled interface also writes a slot per instantiation: the method's prefix (`V_<method>_`) and the closed interface's `TypeId`, read from the type object at run time (`prefix + IPair<string>.TypeId`), without the definition's id. Only the runtime builds the `TypeId` of an array or imported type argument (`IPair<string[]>`, `IPair<Uint8Array>`), so the compiler never writes it as a constant. A call to a doubled interface's method passes the interface type as an extra last argument. On a class that is itself doubled, the definition slot is `Type.InterfaceDispatcher`: it runs the exact instantiation's slot, else the first one that matches by variance. A delegate to such a method binds the exact slot; when the instance has no such slot (a variant view, `ISource<Animal>` over a class with `ISource<Cat>`), `Delegate.Create` and `CreateLateBound` find the one it converts from, as the dispatcher does (`Type.ResolveSlotName`). Calls the compiler makes itself pass defaults for the method's parameters before the interface type (`await foreach` passes `GetAsyncEnumerator`'s token). Other interfaces pay nothing.
- Two C# types do not share a runtime type object. Exceptions remain: a `[JsonType]` is `object` at run time; a static class that `typeof` never gives has no type object of its own; `typeof(Array)` is `typeof(ArrayImpl)`, as `System.Array` is `ArrayImpl`; and types that `[ScriptName]` maps to one native JS constructor share it. This list of those is not complete; the main ones: JS `Array` is `NativeArray` and every closed `NativeArray<T>` (`[ScriptName("Array")]`; `NativeArray<T>` also ignores its type arguments) and the `[Extended]` facades `Queue`, `Stack`, `ArrayList` and `ArrayGrouping`; JS `Function` is `Type`, `Delegate` and `MulticastDelegate`; JS `Number` is `Decimal`; JS `Object` is `Dictionary`. `System.Array`, an `[Extended]` facade over JS `Array` that `NativeArray` shares, is `ArrayImpl` (named `System.Array`) wherever it is a type: `typeof`, `is`, casts, type arguments, `Array[]`. `ArrayImpl` is the base of every managed array, so `new int[1] is Array` holds and a native JS array is not an `Array`. Its static members are unchanged. A static class that `typeof` gives, a closed generic one too, gets a type id and a registration with its name, so `Type[]` can tell it from a JS function or a delegate. Static classes are ordered after `System.Type`, whose initializer resets the registry. In a dev live patch, the first `typeof` of a static class is new demand, so the patch falls back to a full emit.

## Consequences

Positive:

- class inheritance stays aligned with JavaScript runtime behavior
- interface checks remain possible without abusing the prototype chain
- base-type and interface relationships stay explicit and queryable through runtime metadata

Negative:

- class inheritance and interface membership use different underlying mechanisms
- subtle bugs are possible if interface metadata is not kept in sync with emitted type registration

## References

- [docs/adr/0007-define-the-javascript-runtime-type-model.md](0007-define-the-javascript-runtime-type-model.md)
- [Sources/Framework/mscorlib/Type.cs](../../Sources/Framework/mscorlib/Type.cs)
- [Sources/Compiler/NScript.Converter/DependencyBuilder/InheritanceDependencyBuilder.cs](../../Sources/Compiler/NScript.Converter/DependencyBuilder/InheritanceDependencyBuilder.cs)
- [Sources/Compiler/NScript.Converter/TypeSystemConverter/TypeConverter.cs](../../Sources/Compiler/NScript.Converter/TypeSystemConverter/TypeConverter.cs)
- [Sources/Compiler/NScript.Converter/TypeSystemConverter/ReferenceTypeConverter.cs](../../Sources/Compiler/NScript.Converter/TypeSystemConverter/ReferenceTypeConverter.cs)
- [Sources/Compiler/NScript.Converter/TypeSystemConverter/InterfaceTypeConverter.cs](../../Sources/Compiler/NScript.Converter/TypeSystemConverter/InterfaceTypeConverter.cs)