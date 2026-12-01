# Changelog

All notable changes to this project are documented in this file.

## [6.0.0] - 2026-12-01

Adds .NET 11 and C# 15 union pattern matching, drops the out-of-support `net8.0` target, and adds three chaining methods requested upstream.

### Breaking Changes

- **Dropped the `net8.0` target framework.** .NET 8 and .NET 9 reached end of support in November 2026. The package now targets `netstandard2.0;net10.0;net11.0`. .NET 8 and .NET 9 projects still restore and run the `netstandard2.0` assembly, which has no `params ReadOnlySpan<T>` overloads of `Combine`, `CombineAll` and `AppendErrors`. After recompiling, calls that pass items individually (`Combine(a, b)`) bind to the `params T[]` overloads; code that passes an explicit `ReadOnlySpan<T>` must convert it first (for example `span.ToArray()`). Collection expressions targeting `ErrorOr` (`ErrorOr<int> r = [e1, e2];`) no longer compile on .NET 8/9 because the `netstandard2.0` builders cannot take a span; use `ErrorOrFactory.From(new List<Error> { e1, e2 })` instead. Binaries compiled against 5.x for `net8.0` must be recompiled.

### Added

- **`net11.0` target with C# 15 union support.** `ErrorOr<TValue>` is a [custom union](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/union#union-member-providers) with cases `TValue` and the new `Failure` type (`First`, `All`), so `result switch { User u => ..., Failure f => ... }` is checked for exhaustiveness. Existing property patterns such as `result is { IsError: true }` keep their meaning. The upstream draft calls the error case `Errors` ([error-or#238](https://github.com/error-or/error-or/pull/238)); here it is `Failure` because `TylerSoftware.ErrorOr.Errors` is already a namespace.
- **`ThenGuard` / `ThenGuardAsync`**: like `ThenEnsure`, but the guard may return a different value type, which is discarded ([error-or#209](https://github.com/error-or/error-or/pull/209)).
- **`ElseIfFirst` / `ElseIfFirstAsync`**: recover only when the first error matches an `ErrorType` or a predicate ([error-or#240](https://github.com/error-or/error-or/issues/240)).
- **`AlwaysDo` / `AlwaysDoAsync`**: run a side effect on both success and error ([error-or#241](https://github.com/error-or/error-or/issues/241)).
- The test suite now also runs on .NET Framework 4.8 (Windows only), covering the `netstandard2.0` assembly.

### Changed

- C# language version 15. Build-only dependencies bumped: `Microsoft.SourceLink.GitHub` 11.0.100, `DotNet.ReproducibleBuilds` 2.0.5, `StyleCop.Analyzers` 1.3.180 (stable). Test-only bumps: `Microsoft.NET.Test.Sdk` 18.12.0, `coverlet.collector` 10.1.1.
- CI installs the .NET 10 and .NET 11 SDKs; the AOT smoke test publishes for `net11.0`.

## [5.1.0] - 2026-10-02

Performance pass targeting `net8.0` and `net10.0`, plus a `ToString()` fix. Binary compatible; see the expression-tree note below for the one source-level caveat.

### Added

- **`params ReadOnlySpan<T>` overloads** (`net8.0`+) for `ErrorOrExtensions.Combine`, `CombineAll`, and `AppendErrors`. Callers that pass arguments individually (`Combine(a, b, c)`) bind to these after recompiling, so no `params` array is allocated. The `params T[]` overloads remain and are used on `netstandard2.0`.
- **Expression-tree caveat:** inside an expression tree, an expanded call such as `Combine(a, b)` now binds to the `ReadOnlySpan<T>` overload and fails to compile (CS8640/CS9226), the same trade-off .NET 9 made for its own `params` span overloads. Pass an explicit array (`Combine(new[] { a, b })`) to keep using the array overload there.

### Fixed

- `ErrorOr<T>.ToString()` threw `InvalidOperationException` in both states, because the compiler-generated record printer read the guarded `Errors`/`Value`/`FirstError` properties. It now prints `ErrorOr { IsError = False, Value = 5 }` or `ErrorOr { IsError = True, Errors = [...] }`.

### Performance

Measured with BenchmarkDotNet 0.15.8 on .NET 8.0 and .NET 10.0 (x64):

| Scenario | .NET 8 before → after | .NET 10 before → after |
|---|---|---|
| `Combine(a, b, c)`, all values | 11.6 ns / 104 B → 2.1 ns / 0 B | 13.1 ns / 104 B → 1.8 ns / 0 B |
| `CombineAll(a, b, c)`, all values | 21.7 ns / 176 B → 10.2 ns / 72 B | 23.0 ns / 176 B → 9.8 ns / 72 B |
| `AppendErrors(e1, e2)` | 44.8 ns / 240 B → 24.8 ns / 152 B | 39.1 ns / 240 B → 29.9 ns / 152 B |
| `ErrorOr<int> r = [e1, e2];` | 28.3 ns / 208 B → 16.7 ns / 120 B | 120.6 ns / 208 B → 17.8 ns / 120 B |
| `foreach` over a value-state `ErrorOr` | 10.9 ns / 96 B → 2.2 ns / 0 B | 2.2 ns / 32 B → 0.5 ns / 0 B |

- `Combine` / `CombineAll` allocate the error list only when an error is present; `CombineAll` allocates its (presized) value list only when a value is present.
- `GetEnumerator()` on a value-state result returns the cached empty-array enumerator instead of allocating an empty list.
- The collection-expression builder no longer allocates an intermediate array. It and the span `AppendErrors` copy element-wise, because bulk-copying `Error` structs from a stack buffer (what collection expressions and `params` spans pass) goes through a write-barrier path that measured 5-10x slower.

## [5.0.1] - 2026-10-01

Syncs with upstream [`error-or/error-or`](https://github.com/error-or/error-or) `main` after 2.1.1. No public API changes.

### Fixed

- `ErrorOr<T>.GetHashCode()` now uses `EqualityComparer<T>.Default` (upstream [#212](https://github.com/error-or/error-or/pull/212)).
- `ErrorsOrEmptyList` returns a new empty list on each call instead of a shared mutable instance, so mutating it can no longer leak into other results.

### Changed

- `CHANGELOG.md` is now included in the NuGet package (upstream [#202](https://github.com/error-or/error-or/pull/202)).
- Bumped `Microsoft.SourceLink.GitHub` to 10.0.303 (build-only; fixes [CVE-2026-62900](https://github.com/advisories/GHSA-23fw-v26w-5fgq) in `Microsoft.Build.Tasks.Git`).
- Bumped `Microsoft.NET.Test.Sdk` to 18.7.0 (test-only).

## [5.0.0] - 2026-06-14

This release brings the library to full feature parity with upstream [`amantinband/error-or`](https://github.com/amantinband/error-or) **2.1.1** and modernizes the packaging and publishing pipeline. It is a major version because new members were added to the public `IErrorOr` interface and the `net9.0` target framework was dropped.

### Breaking Changes

- **Dropped `net9.0` target framework**: .NET 9 reached end of support in May 2026. The library now targets `netstandard2.0;net8.0;net10.0`. Projects targeting .NET 9 continue to work transparently by resolving the `net8.0` assembly.
- **New `IErrorOr` interface members**: `IsSuccess`, `GetEnumerator()`, and an `IRecordable` base interface were added to `IErrorOr`. Code that *implements* `IErrorOr` directly must add these members. The built-in `ErrorOr<T>` already implements them, so consumers that only *use* `ErrorOr<T>` are unaffected.

### Added

- **`IsSuccess` property** on `ErrorOr<T>` and `IErrorOr` — the inverse of `IsError`. Based on [amantinband/error-or#159](https://github.com/amantinband/error-or/pull/159).
- **`ThenEnsure` / `ThenEnsureAsync`** — run a validation that may produce errors while preserving the original value on success. Includes `Task<ErrorOr<T>>` extension variants.

```csharp
ErrorOr<int> result = value.ThenEnsure(v => v > 0 ? v : Error.Validation());
```

- **`Else` / `ElseAsync` overloads returning `ErrorOr<T>`** — recover from an error by returning a new `ErrorOr<T>` (value or errors). Includes `Task<ErrorOr<T>>` extension variants.
- **`IEnumerable<Error>` overloads** for `ErrorOrFactory.From`, `ErrorOrFactory.FromAsync`, and `ToErrorOr`.
- **Expanded `ToErrorOrAsync` family**: `Task<Error>`, `Task<List<Error>>`, `Task<Error[]>`, and `Task<IEnumerable<Error>>`.
- **Expanded `FromAsync` family**: `Task<Error[]>` and `Task<IEnumerable<Error>>`.
- **`GetEnumerator()`** on `ErrorOr<T>` / `IErrorOr` — enumerates the errors (empty when the state is a value).
- **Recording subsystem** — `IRecordable`, `IRecordingSerializer<TOutput>`, and `ErrorOr<T>.GetRecording<TOutput>(...)` for serializing the value/errors without knowing the concrete type. Based on [amantinband/error-or#184](https://github.com/amantinband/error-or/pull/184), [#189](https://github.com/amantinband/error-or/pull/189).

```csharp
string recording = result.GetRecording(new MyJsonRecordingSerializer());
```

- **Collection-expression support for the interfaces** `IErrorOr<T>` and `IErrorOr` (in addition to `ErrorOr<T>`).

### Changed / Infrastructure

- **Trusted Publishing**: NuGet publishing migrated from a long-lived API key to OIDC Trusted Publishing (`NuGet/login@v1`) with short-lived tokens. Requires a Trusted Publishing policy on nuget.org and a `NUGET_USER` repository variable.
- **Reproducible builds**: added `DotNet.ReproducibleBuilds`, explicit portable PDBs (`DebugType=portable`).
- **Package validation**: enabled `EnablePackageValidation` with a `4.0.0` baseline; intentional breaks for this release are documented in `src/CompatibilitySuppressions.xml`.
- **Central Package Management**: dependency versions consolidated in `Directory.Packages.props`.
- **Dependency bumps**: `Microsoft.SourceLink.GitHub` 10.0.300, `Microsoft.NET.Test.Sdk` 18.6.0, `coverlet.collector` 10.0.1.

### Notes

- **`FromAsync` divergence from upstream**: our `ErrorOrFactory.FromAsync` overloads accept `Task<...>` inputs and await them, whereas upstream's `FromAsync` accepts non-`Task` inputs and wraps them in a `Task`. The synchronous `From` overloads are equivalent across both.
- The aggregation API (`Combine`, `CombineAll`, `AppendErrors`) and `IErrorOr.ValueObject` remain available in this fork and have no upstream equivalent.

---

## [4.0.0] - 2026-04-11

### Breaking Changes

- **Namespace change**: the root namespace changed from `ErrorOr` to `TylerSoftware.ErrorOr` (errors live in `TylerSoftware.ErrorOr.Errors`, result types in `TylerSoftware.ErrorOr.Results`). Update your `using` directives accordingly.

### Changed

- **AOT/trimming hardening**: additional fixes so the library is fully Native AOT and trimming compatible under the new namespace.
- **Test framework migration**: tests migrated from FluentAssertions to Shouldly.

---

## [3.1.0] - 2026-01-15

### Added

- **ElseDo/ElseDoAsync Methods**: Execute side effects on error state without transforming the result
  - `ElseDo(Action<List<Error>>)` - execute action when in error state, return original ErrorOr
  - `ElseDoAsync(Func<List<Error>, Task>)` - async variant
  - Extensions for `Task<ErrorOr<T>>` included
  - Based on [amantinband/error-or#117](https://github.com/amantinband/error-or/pull/117), addresses [#139](https://github.com/amantinband/error-or/issues/139)

```csharp
errorOr
    .ThenDo(val => Console.WriteLine("Success!"))
    .ElseDo(errors => Console.WriteLine($"Failed with {errors.Count} errors"));
```

- **ToErrorOrAsync Extension**: Convert async results directly to `Task<ErrorOr<T>>`
  - Based on [amantinband/error-or#122](https://github.com/amantinband/error-or/pull/122)

```csharp
return await repository.GetByIdAsync(id)
    .ToErrorOrAsync()
    .FailIf(x => x is null, Errors.NotFound);
```

- **Error Aggregation Methods**: Combine multiple ErrorOr instances or append errors
  - `Combine<T>(params ErrorOr<T>[])` - returns first value or all errors combined
  - `CombineAll<T>(params ErrorOr<T>[])` - returns all values as list or all errors combined
  - `AppendErrors(params Error[])` - append additional errors to an ErrorOr
  - Based on [amantinband/error-or#125](https://github.com/amantinband/error-or/pull/125), addresses [#120](https://github.com/amantinband/error-or/issues/120)

```csharp
var combined = ErrorOrExtensions.Combine(result1, result2, result3);
var withMoreErrors = result.AppendErrors(Error.Validation("Additional error"));
```

- **ValueObject Property on IErrorOr Interface**: Access value without knowing generic type
  - Enables logging/serialization scenarios where type is unknown
  - Based on [amantinband/error-or#136](https://github.com/amantinband/error-or/pull/136), addresses [#121](https://github.com/amantinband/error-or/issues/121)

```csharp
IErrorOr result = GetSomeResult();
if (!result.IsError)
    logger.Log(result.ValueObject);
```

- **Collection Expression Support**: Use C# 12 collection expressions to create ErrorOr from errors
  - Based on [amantinband/error-or#133](https://github.com/amantinband/error-or/pull/133)

```csharp
ErrorOr<int> result = [Error.Validation(), Error.NotFound()];
```

- **Additional Factory Methods**: Create ErrorOr from single error or error collections
  - `ErrorOrFactory.From<T>(Error)` - from single error
  - `ErrorOrFactory.From<T>(List<Error>)` - from error list
  - `ErrorOrFactory.From<T>(Error[])` - from error array
  - `ErrorOrFactory.FromAsync<T>(...)` - async variants
  - Based on [amantinband/error-or#129](https://github.com/amantinband/error-or/pull/129), [#134](https://github.com/amantinband/error-or/pull/134)

```csharp
ErrorOr<int> result = ErrorOrFactory.From<int>(Error.Unexpected());
ErrorOr<int> multiple = ErrorOrFactory.From<int>([error1, error2]);
```

### Changed

- **Null Check Optimization**: Removed redundant null check in error collection constructor
  - Based on [amantinband/error-or#128](https://github.com/amantinband/error-or/pull/128), [#135](https://github.com/amantinband/error-or/pull/135)

### Fixed

- **README Documentation**: Fixed custom error type example to use correct accessor visibility
  - Based on [amantinband/error-or#118](https://github.com/amantinband/error-or/pull/118)

---

## [3.0.0] - 2026-01-12

### Breaking Changes

- **Package Rename**: Package has been renamed from `ErrorOr` to `TylerSoftware.ErrorOr`
  - Update your package reference: `dotnet add package TylerSoftware.ErrorOr`
  - No namespace changes - still use `using ErrorOr;`

### Added

- **.NET 9.0 Support**: Added `net9.0` target framework with C# 13 features
- **.NET 10.0 Support**: Added `net10.0` target framework with C# 14 features
- **AOT Compatibility**: Full Native AOT compilation support for `net8.0+` targets
- **Trimming Support**: Library is now fully trimming compatible for `net8.0+` targets
- **Source Link**: Integrated Source Link for improved debugging experience
- **Symbol Packages**: `.snupkg` symbol packages now published to NuGet.org
- **Deterministic Builds**: Enabled deterministic builds for reproducibility

### Changed

- Updated CI/CD workflows to test against .NET 8, 9, and 10
- Updated test project to multi-target .NET 8, 9, and 10
- Updated GitHub Actions to v4
- Modernized project file structure with better organization

### Infrastructure

- Added `IsAotCompatible` property for AOT analyzer support
- Added `Microsoft.SourceLink.GitHub` for source debugging
- Enabled `ContinuousIntegrationBuild` for CI environments
- Updated test dependencies to latest versions

---

## [2.0.0] - 2024-03-26

### Added

- `FailIf`

```csharp
public ErrorOr<TValue> FailIf(Func<TValue, bool> onValue, Error error)
```

```csharp
ErrorOr<int> errorOr = 1;
errorOr.FailIf(x => x > 0, Error.Failure());
```

### Breaking Changes

- `Then` that receives an action is now called `ThenDo`

```diff
-public ErrorOr<TValue> Then(Action<TValue> action)
+public ErrorOr<TValue> ThenDo(Action<TValue> action)
```

```diff
-public static async Task<ErrorOr<TValue>> Then<TValue>(this Task<ErrorOr<TValue>> errorOr, Action<TValue> action)
+public static async Task<ErrorOr<TValue>> ThenDo<TValue>(this Task<ErrorOr<TValue>> errorOr, Action<TValue> action)
```

- `ThenAsync` that receives an action is now called `ThenDoAsync`

```diff
-public async Task<ErrorOr<TValue>> ThenAsync(Func<TValue, Task> action)
+public async Task<ErrorOr<TValue>> ThenDoAsync(Func<TValue, Task> action)
```

```diff
-public static async Task<ErrorOr<TValue>> ThenAsync<TValue>(this Task<ErrorOr<TValue>> errorOr, Func<TValue, Task> action)
+public static async Task<ErrorOr<TValue>> ThenDoAsync<TValue>(this Task<ErrorOr<TValue>> errorOr, Func<TValue, Task> action)
```

## [1.10.0] - 2024-02-14

### Added

- `ErrorType.Forbidden`
- README to NuGet package

## [1.9.0] - 2024-01-06

### Added

- `ToErrorOr`
