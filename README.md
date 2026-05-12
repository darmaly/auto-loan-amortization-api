# auto-loan-amortization-api

## Why this exists

A C# / ASP.NET Core 10 Web API that models subprime auto loans, generates amortization schedules, and tracks payment history using Entity Framework Core 10 and SQLite. Subprime APR ranges (0.01–0.35) are treated as the normal case, not an edge case — that is the lending segment this project models. The math is computed in a framework-free `LoanEngine.Core` library so it stays unit-testable without the ASP.NET host.

## What it does

_Filled in Phase 7 after the API is built._

## Tech stack

| Layer | Choice |
| --- | --- |
| Runtime | .NET 10 |
| Web framework | ASP.NET Core 10 (controllers) |
| Domain | C# class library (LoanEngine.Core, framework-free) |
| Persistence | Entity Framework Core 10 + SQLite |
| Validation | DataAnnotations |
| Tests | xUnit + FluentAssertions |
| CI | GitHub Actions |
| License | MIT |

## Run locally

_Filled in Phase 7 after the API is built._

## Example curl calls

_Filled in Phase 7 after the API is built._

## Design decisions

_Filled in Phase 7 after the API is built._

## Testing

_Filled in Phase 7 after the API is built._

## Intentionally not built

_Filled in Phase 7 after the API is built._

## What I learned

_Filled in Phase 7 after the API is built._
