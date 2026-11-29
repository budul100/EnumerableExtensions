# EnumerableExtensions

[![NuGet](https://img.shields.io/nuget/v/budul.EnumerableExtensions.svg)](https://www.nuget.org/packages/budul.EnumerableExtensions) [![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

A collection of extension methods for working with enumerable data in .NET, providing utilities for counting, merging, converting, grouping and manipulating collections.

## Installation

```powershell
dotnet add package budul.EnumerableExtensions
```

Targets `net10.0`.

## Features

### Counting & Aggregation
- `CountOrDefault<T>()` - Returns count or 0 if null/empty
- `MaxOrDefault<T>()` / `MaxOrNull<T>()` - Safe max operations
- `MinOrDefault<T>()` / `MinOrNull<T>()` - Safe min operations

### Merging
- `Merge()` - Combines non-null items into a delimited string with optional sorting and distinct filtering
- `Merge<T, TProp>()` - Merges items by selecting a specific property

### Conversion
- `ToArrayOrDefault()` - Converts to array or returns null if empty
- `ToListOrDefault()` - Converts to list or returns null if empty
- `AsSingleEnumerable()` / `AsArray()` / `AsList()` - Wraps a single value

### Grouping & Chaining
- `ChunkAfter()`, `ChunkBefore()`, `SplitAt()`, `SplitAtChange()`, `Framed()`
- `GroupByHash()` - Groups by the values of several properties
- `ToPairs()`, `ToTriples()`, `ToConsecutivePairs()`, `ToConsecutiveTriples()`, `DistinctSuccessive()`

### Sequences
- `MapSequence()` - Finds a sequence inside a master track (KMP) and maps the master indexes to the input items

### Checks & filtering
- `AnyItem()` / `AnyItemNonDefault()` - True if the sequence has items (or items which are not the default)
- `IfAny()` / `IfAnyNonDefault()` - The sequence itself, or an empty sequence instead of null
- `NonDefaults()` - Items which are not the default of their type

### Comparing
- `ContainsOrEmpty()` - True if the item is contained, or if the sequence is null or empty
- `EqualsOrDefault()` / `SequenceEqualOrDefault()` - Null tolerant comparisons
- `FirstNonNullOrDefault()` - First property value which is not the default

### Indexing
- `Count()` on the non-generic `IEnumerable`, `CountEqualsOrSingle()`, `ElementAtOrSingle()`, `Indexes()`

## Usage Example

```csharp
using EnumerableExtensions;
var items = new[] { "c", "b", "a", "c" };

// Merge with sorting and distinct
string result = items.Merge(); // "a,b,c"

// Merge without sorting (still distinct)
string unsorted = items.Merge(preventSort: true); // "c,b,a"

// Merge without sorting and without distinct
string raw = items.Merge(preventSort: true, preventDistinct: true); // "c,b,a,c"

// Safe counting
int count = items.CountOrDefault(); // 4
```

## Migration to 2.0

- Target framework is `net10.0` only (previously .NET Standard 2.0 / 2.1, .NET 7 / 8).
- `AsEnumerable<T>(this T)` is now `AsSingleEnumerable<T>(this T)`, the old name hijacked `System.Linq.Enumerable.AsEnumerable` for arrays and lists.
- `ToConsecutivePairs` and `ToConsecutiveTriples` return nothing for an empty sequence.
- `Merge` keeps default values of value types (e.g. `0`), sorts numbers numerically and strings ordinally.
- `GroupByHash` compares the property values themselves instead of a hash, the dependency on `budul.HashExtensions` is gone.
- Argument validation of iterator based methods now happens at the call, not at the first enumeration.

## Build and test

```powershell
dotnet build
dotnet test
```

The tests use xUnit.net v3 on Microsoft.Testing.Platform, the runner is configured in `global.json`.

## License

MIT, see [LICENSE](LICENSE).
