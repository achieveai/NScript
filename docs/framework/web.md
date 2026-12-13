# Framework Web & DOM

> **Audience:** *App authors*.

## TL;DR

`System.Web` and `System.Web.Html` are NScript's typed bindings to the browser environment. `System.Web` covers the global helpers (`encodeURIComponent`, `JSON`, timers, `XMLHttpRequest`, `WebSocket`, `Performance`); `System.Web.Html` covers the DOM (`Document`, `Element`, all common element subclasses, events). Both are thin façades modelled via the `[ImportedType]` / `[Extended]` attribute pattern (see [ADR 0010](../adr/0010-model-native-javascript-types-through-attributed-clr-facades.md) and [interop/json-and-imported-types.md](../interop/json-and-imported-types.md)).

## Reference — `System.Web`

| Type | Purpose |
|---|---|
| `Globals` | `[GlobalMethods]` static class. Hosts `EncodeURIComponent`, `DecodeURIComponent`, `EncodeURI`, `DecodeURI`, `SetTimeout`, `ClearTimeout`, `SetInterval`, etc. |
| `Window` | The browser window. Lives in `System.Web.Html`. |
| `JSON` | `JSON.Parse(string)` / `JSON.Stringify(object)` — the standard JS `JSON` global with .NET-shaped names. |
| `Blob`, `URL` | Standard `Blob` and `URL` constructors. `URL.CreateObjectURL`, `RevokeObjectURL`. |
| `WebSocket` | Browser WebSocket API. |
| `XMLHttpRequest` | XHR with `ReadyState` enum, `OnReadyStateChange`, `Open`, `Send`, response props. |
| `Performance` | `performance.now()` and the timing API. |
| `IdleDeadline`, `IdleRequestOptions` | `Globals.RequestIdleCallback(callback[, options])` and `CancelIdleCallback(handle)`, next to `RequestAnimationFrame`. A direct call to the global: Safari lacks it and throws a ReferenceError. The timeout queues the callback; it does not fix a start time. |

## Reference — `System.Web.Html`

| Type | Purpose |
|---|---|
| `Document` | Static-style accessors for the `document` global: `GetElementById`, `CreateElement`, `Body`, `QuerySelector`, etc. |
| `Element` (base) | Common DOM element surface: `InnerHTML`, `ClassName`, `Style`, `AddEventListener`, attribute getters / setters, `OffsetWidth`, `OffsetHeight`, `GetBoundingClientRect`, etc. |
| Element subclasses | `DivElement`, `InputElement`, `AnchorElement`, `ImageElement`, `CanvasElement`, `TableElement` / `TableRowElement` / `TableCellElement`, `FormElement`, `SelectElement`, `OptionElement`, `TextAreaElement`, `IFrameElement`, `MediaElement`, `AudioElement`, `VideoElement`, `ScriptElement`, `MapElement`, `AreaElement` |
| Events | `ElementEvent` (base), `MutableEvent`, `MessageEvent`, `ErrorEvent`, `TouchEvent`, `WheelEvent`, `GestureEvent`, `CustomEvent`. Constructible with an init: `Event`, `KeyboardEvent`, `MouseEvent`, `PointerEvent`, `FocusEvent`, `InputEvent`, `CompositionEvent`, `ClipboardEvent` |
| Form / file APIs | `FormData`, `FileInput`, `File`, `FileReader`, `DataTransfer` |
| Layout | `ClientRect`, `Style`, `TokenList`, `NodeCollection`, `DomList<T>`, `Orientation` |
| Selection and focus | `Selection` from `Document.GetSelection()` (anchor/focus node and offset, `SetBaseAndExtent`, `AddRange`, `RemoveAllRanges`), `DomRange` (the browser's `Range`, named apart from `System.Range`; from `Document.CreateRange()` or `new DomRange()`; no layout reads), `Element.Focus(new FocusOptions { PreventScroll = true })` |
| Geo / graphics | `GeoLocation/`, `Graphics/` (canvas helpers) |
| Other browser APIs | `ResizeObserver` (sizes only through its callback), `DOMParser`, `ShadowRoot` (only its own members; `FirstChild`/`LastChild` are nodes, since they can be text or comments) from `Element.AttachShadow` / `Element.ShadowRoot`, `CanvasElement.ToBlob` (null when no blob can be made; an unsupported type gives PNG), `Window.OnErrorHandler` (`window.onerror`) |

The full file list is under `Sources/Framework/System.Web/` and `Sources/Framework/System.Web.Html/`.

## Quick start

### Mutate the DOM

```csharp
using System.Web.Html;

var container = Document.GetElementById("app");
container.InnerHTML = "<h1>Hello!</h1>";
container.ClassName = "ready";
```

### Listen to events

```csharp
using System.Web.Html;

var btn = Document.GetElementById("save");
btn.AddEventListener("click", evt =>
{
    evt.PreventDefault();
    DoSave();
});
```

### Build and dispatch an event

```csharp
var keyDown = new KeyboardEvent("keydown", new KeyboardEventInit { Key = "a", CtrlKey = true, Bubbles = true, Cancelable = true });
bool notCanceled = editor.DispatchEvent(keyDown);
// emits: editor.dispatchEvent(new KeyboardEvent("keydown", { key: "a", ctrlKey: true, bubbles: true, cancelable: true }))
```

Each init is a `[JsonType]`, so only the keys you set reach the browser. A handler still gets an `ElementEvent`; cast it (`(InputEvent)evt`) to read a type's own members.

- `ElementEvent` flattens the members of every event kind. A member is undefined, not false or null, only when the native event lacks it. `IsComposing` exists only on key and input events, so `evt.IsComposing == false` is false on a click; test `!evt.IsComposing`. `RelatedTarget` is null on a click or any other mouse, pointer or focus event without one, and undefined on key, input or change events; `== null` is true for both.
- A cast and a bare `evt is InputEvent` check nothing at run time; the bare `is` only checks for null.
- A declaration pattern, `evt is InputEvent input`, does check the native type at run time, through NScript's `AsType` helper.
- `evt.Type` is only a name, and not even the browser settles the type: a checkbox fires `input` as a plain `Event`, while a text box fires an `InputEvent`. `new Event("beforeinput")` is not an `InputEvent` either. Trust the name only for a producer you know; otherwise use `evt is InputEvent input`.
- `DispatchEvent` returns false if the event is canceled, else true. An event that is already canceled returns false even when no handler runs.

### Fetch JSON via XHR

```csharp
using System.Web;

void LoadItems(Action<string[]> onSuccess)
{
    var xhr = new XMLHttpRequest();
    xhr.Open("GET", "/api/items", true);
    xhr.OnReadyStateChange = () =>
    {
        if (xhr.ReadyState != ReadyState.Done) return;
        if (xhr.Status != 200) return;
        var ids = (string[])JSON.Parse(xhr.ResponseText);
        onSuccess(ids);
    };
    xhr.Send(null);
}
```

### Cross the EventBinder boundary

DOM events on `Element` subclasses route through `Sunlight.Framework.EventBinder`, which is what `[CallContext]` uses to root a new ambient context per user gesture. If you bypass `Element.AddEventListener` (e.g. by using `[Script]` to hand-roll `addEventListener`), call-context propagation may break. Always prefer the typed `AddEventListener` overload. See [ADR 0014](../adr/0014-standardize-the-observable-framework-as-the-reactive-binding-contract.md).

## Examples

### Use `Globals` static helpers

```csharp
using System.Web;

string url = Globals.EncodeURI("/path with spaces?x=1");
int handle = Globals.SetTimeout(() => Console.WriteLine("tick"), 100);
Globals.ClearTimeout(handle);
```

`Globals` is annotated `[GlobalMethods]`, so calls compile to bare JS function calls (`encodeURI(...)`) rather than `Globals.encodeURI(...)`.

### Read layout-sensitive measurements

Layout reads (`OffsetWidth`, `GetBoundingClientRect`, …) trigger forced reflow if interleaved with writes. Batch them via the `Sunlight.Framework.LayoutBatcher` async-property pattern when reading at scale; see [ADR 0015](../adr/0015-defer-layout-sensitive-dom-reads-and-batch-them.md) and the `framework/sunlight-core.md` section on `LayoutBatcher`.

### File upload via `FormData`

```csharp
var form = new FormData();
form.Append("file", fileInput.Files[0]);
form.Append("description", "screenshot");

var xhr = new XMLHttpRequest();
xhr.Open("POST", "/upload", true);
xhr.Send(form);
```

## Known gotchas

### `Element` is not `[JsonType]`

`Element` and its subclasses are `[ImportedType]` façades — they wrap real native DOM objects. Do not pass them through `structuredClone`, `JSON.stringify`, IndexedDB `put()`, or any path that expects a plain data record. Use a `[JsonType]` DTO for serialisable data; see [interop/json-and-imported-types.md](../interop/json-and-imported-types.md).

### Property access compiles to property access — no defensive nulls

`element.InnerHTML = ...` is a direct property write. If `element` is `null` (the lookup failed), you'll get a TypeError at runtime, not a `NullReferenceException`. Consider `if (element != null)` or use `Document.QuerySelector` and check the result.

### Event handler `this` in lambdas

C# lambdas capture the outer `this`. The compiler binds DOM event handlers so the lambda's `this` is *not* the element that fired the event. If you need the firing element, read `evt.Target` (or the more specific `evt.CurrentTarget`).

### `CustomEvent` does not survive `[Conditional]` argument stripping

`Logger.Debug("event", new string[]{"type", evt.Type})` — if the `evt` capture lives only inside the call, `[Conditional("DEBUG")]` strips the entire call site in Release including the `evt.Type` read. Don't rely on Trace/Debug calls for event-side effects.

### `[Script]` attributes on extern methods

Many `System.Web` methods are `extern` with a `[Script]` body. If you reference these methods from outside the `System.Web` assembly via reflection-style helpers, the body is still inlined — but if you copy/paste-clone a method without copying its `[Script]` attribute, the resulting method is a no-op.

## Breaking changes in 1.1.30

These bindings changed to match the browser (#239). Each one breaks code that compiled before.

- **`DataTransfer.Items` is typed `DataTransferItemList`, not `NativeArray<DataTransferItem>`.** At run time `dt.items` was always the browser's `DataTransferItemList`. That object has `length`, `[i]`, `add`, `remove` and `clear`, but no `Array` methods.
  - Before: the C# type was `NativeArray<DataTransferItem>`. These compiled on it:
    - `Length` and `[i]`;
    - the `NativeArray<T>` methods: `Join`, `Push`, `Pop`, `Shift`, `Unshift`, `Reverse`, `Slice`, `Splice`, `Concat`, `IndexOf`, `InsertAt`, `RemoveAt`, `Sort`;
    - the `GetArray()` extension, which returned a C# `DataTransferItem[]`;
    - passing `dt.Items` to a `NativeArray<DataTransferItem>` local, field or parameter.
  - `Map`, `Filter` and `foreach` on `dt.Items` never compiled: `NativeArray<T>` has none of them.
  - What ran in the browser:
    - `Length` and `[i]` worked.
    - Every `NativeArray<T>` method failed with a `TypeError`: each one calls an `Array` method, such as `join` or `splice`, that the list lacks.
    - `GetArray()` worked. It wraps the live list without copying it. `foreach`, LINQ, `Length` and `[i]` on that array read the list by index. Only the array's own copy or search members, such as `IndexOf`, `Contains` or `Clone`, failed.
  - Now: only `Length`, `[i]`, `Add(file)`, `Add(data, type)`, `Remove(i)` and `Clear()` compile. These now fail to compile:
    - `GetArray()`;
    - assignments to `NativeArray<DataTransferItem>`;
    - the `NativeArray<T>` methods.
    The first two worked before; the methods already failed at run time.
  - Fix: replace a `GetArray()` loop or a `NativeArray<DataTransferItem>` variable with an index loop: `for (int i = 0; i < dt.Items.Length; i++) { var item = dt.Items[i]; }`. To change the list, use `Add`, `Remove(i)` and `Clear()`.
- **`new Event()` with no arguments no longer compiles.** The parameterless constructor is now `protected`, for subclass facades. In the browser it threw a `TypeError` anyway. Fix: `new Event(type)` or `new Event(type, init)`.
- **`ClipboardEvent` maps to the browser's `ClipboardEvent`, not `Object`.** `new ClipboardEvent(type, init)` now builds a real event. Casts to it still emit nothing.
- **`DispatchEvent(null)` on an element or a document is ambiguous (CS0121).** Both `DispatchEvent(Event)` and the older `DispatchEvent(MutableEvent)` take it. Fix: pass a typed event, or cast: `DispatchEvent((Event)null)`.

## Diagnostics

| Symptom | Cause |
|---|---|
| `Cannot read properties of null (reading 'innerHTML')` | `Document.GetElementById` returned null (DOM not ready, or wrong id) |
| `JSON.parse: unexpected token` | XHR returned HTML / 4xx body instead of JSON; check `xhr.Status` first |
| `evt.target` is undefined in handler | Bound the listener with raw `[Script]` instead of typed `AddEventListener` |
| Layout thrash / slow scroll | Read/write/read interleave; route layout reads through `LayoutBatcher` |

## Cross-links

- [ADR 0010 — Imported types pattern](../adr/0010-model-native-javascript-types-through-attributed-clr-facades.md)
- [ADR 0015 — Layout-batched DOM reads](../adr/0015-defer-layout-sensitive-dom-reads-and-batch-them.md)
- [Interop attributes reference](../interop/attributes.md)
- [JsonType / ImportedType patterns](../interop/json-and-imported-types.md)
- [Sunlight Core](sunlight-core.md) for `EventBinder`, `CallContext`, and `LayoutBatcher`
