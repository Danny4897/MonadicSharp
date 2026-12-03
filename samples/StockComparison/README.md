# One stock check, three implementations

Compare the same stock check in idiomatic C#, C# with MonadicSharp, and Klexir. [Try the browser playground first](https://danny4897.github.io/MonadicSharp/playground.html) if you want to see the cases without installing anything. The playground simulates the check; this sample runs a real ASP.NET Core API.

## Start with C# and MonadicSharp

From this directory, with the .NET 11 SDK:

```sh
dotnet test StockComparison.slnx -c Release
dotnet run --project src/StockComparison.Api --no-launch-profile --urls http://localhost:5055
```

Open `http://localhost:5055` for the routes available in that build. Send the same JSON to either implementation. For example, on macOS, Linux, or Git Bash:

```sh
curl -i http://localhost:5055/stock/monadicsharp \
  -H 'Content-Type: application/json' \
  -d '{"sku":"MS-42","quantity":6}'
```

Try changing the path to `/stock/csharp`. Both respond with HTTP 409 and `{"outcome":"conflict"}`. No database, credentials, or cloud services are required.

| SKU | Quantity | HTTP | Outcome |
| --- | ---: | --- | --- |
| `MS-42` | 2 | 200 | `success` |
| `MS-42` | 0 | 400 | `invalid` |
| `UNKNOWN` | 1 | 404 | `not_found` |
| `MS-42` | 6 | 409 | `conflict` |

There are five units of `MS-42`. The match is case-sensitive; a SKU with surrounding spaces is not the same SKU. The domain validates before looking up stock. The endpoint converts domain outcomes to HTTP in one place. A malformed request is rejected by ASP.NET Core before reaching any implementation.

## Read the comparison

1. **[C# standard](src/StockComparison.Api/CSharpStockCheck.cs).** Three straightforward checks with early returns. This is the baseline; no exceptions for routine failures.
2. **[MonadicSharp](src/StockComparison.Api/MonadicStockCheck.cs).** The same checks compose with `Result<T>` and `Bind`; the first failure stops the chain.
3. **[Klexir](src/StockComparison.Api/StockCheck.klx).** The `.klx` code owns the decisions. The .NET host supplies input, loads the language runtime, and translates the returned outcome. You can start with the first two implementations before setting up Klexir.

## Enable the Klexir comparison

Run these commands from this directory. On Windows, use Git Bash for the bootstrap and example requests.

```sh
sh scripts/bootstrap-klexir.sh
dotnet test StockComparison.slnx -c Release -p:EnableKlexir=true
dotnet run --project src/StockComparison.Api -p:EnableKlexir=true --no-launch-profile --urls http://localhost:5055
```

The same JSON now works at `POST /stock/klexir`. The tests require all three routes when Klexir is enabled. The bootstrap fetches two public source repositories into an ignored directory, at exact commit IDs: [Klexir.Lang](https://github.com/Danny4897/Klexir.Lang/commit/dc3b33fe067d3ccfd1cd2383ef23e6da8e9d6cdf) and [Klexir.Runtime](https://github.com/Danny4897/Klexir.Runtime/commit/aae4da676ce4169338334d74cfe346b0681034c9). These are compatible research snapshots, not a separately installed or released Klexir package.

The [.NET adapter](src/StockComparison.Api/KlexirStockCheck.cs) lexes, parses, and type-checks the embedded file, then calls the function with the real Klexir evaluator. It supplies a generic Unicode blank-string predicate because this snapshot has no equivalent built-in. The `.klx` code decides when to use it and owns the validation, lookup and stock checks. `andThen` chains operations that can fail: an `Err` skips the remaining steps. This sample uses the typed evaluator, not the bytecode compiler.

## Change one rule

Allow at most three units per order. Treat a larger quantity as an invalid request, before stock lookup. Update the shared parity tests first (quantities 4 and 5 previously succeeded), then change each implementation and run the same cases again. Compare where the change lives and whether the precedence is easy to follow.
