# Architecture

## What

An ASP.NET Core HTTP API built as **feature components** following **Clean Architecture**.
Each feature is a self-contained vertical slice in its own project under `src/Features/<Feature>/` that owns one or
more use cases. Every use case belongs to exactly one feature.

## Why

- **Change stays local.** A business change touches one feature project, not five horizontal layers spread across the repo.
- **Business rules are independent of delivery and storage.** Domain and use cases never use ASP.NET Core, hosting,
  configuration or data access, so they are trivially unit-testable and survive framework changes.
- **The structure is enforced, not hoped for.** `tests/Architecture.Tests` fails when a dependency points the wrong
  way, when a comment appears in C# code, or when a feature has no What/Why documentation.
- **Docs carry the why, code carries the how.** Comments rot silently; a feature doc reviewed alongside the code does not.

## Component map

```mermaid
flowchart TB
    api["src/Api<br/>entrypoint · composition root"] --> platform["src/Platform<br/>settings · shared infra"]
    api --> fA
    api --> fB

    subgraph fA["src/Features/&lt;FeatureA&gt;"]
        direction TB
        modA["Module<br/>wiring"] --> adA["Adapters/*<br/>Http · Postgres · ..."]
        adA --> ucA["UseCases<br/>application rules"]
        ucA --> domA["Domain<br/>entities · value objects · errors"]
    end

    subgraph fB["src/Features/&lt;FeatureB&gt;"]
        direction TB
        modB["Module"] --> adB["Adapters/*"] --> ucB["UseCases"] --> domB["Domain"]
    end

    adA --> platform
    adB --> platform
```

## Feature layout

```
src/Features/<Feature>/
├── <Feature>.csproj       may reference Platform only
├── Domain/                entities, value objects, domain errors. Pure C#.
├── UseCases/              one file per use case: <VerbNoun>.cs.
│                          Declares the driven ports (interfaces) it needs, e.g. IOrderRepository.
├── Adapters/
│   ├── Http/              driving adapter: endpoints, request/response records.
│   └── <Tech>/            driven adapters: Postgres, Redis, clients… implement use case ports.
└── <Feature>Module.cs     Add<Feature>() and Map<Feature>() wire this feature.
```

## Dependency rule

Arrows point inward only. Enforced by `tests/Architecture.Tests/DependencyRule.cs`.

| From \ May use   | own Domain | own UseCases | own Adapters | Platform | other feature | Api |
|------------------|:----------:|:------------:|:------------:|:--------:|:-------------:|:---:|
| `Domain`         | ✅         | ❌           | ❌           | ❌       | ❌            | ❌  |
| `UseCases`       | ✅         | ✅           | ❌           | ❌       | ❌            | ❌  |
| `Adapters/*`     | ✅         | ✅           | ✅           | ✅       | ❌            | ❌  |
| Module           | ✅         | ✅           | ✅           | ✅       | ❌            | ❌  |
| `Platform`       | ❌         | ❌           | ❌           | ✅       | ❌            | ❌  |
| `Api`            | ✅         | ✅           | ✅           | ✅       | ✅            | ✅  |

`Domain` and `UseCases` may also not use `Microsoft.AspNetCore.*` or `Microsoft.Extensions.*`.

Features never use each other. When feature A needs something from feature B, A's use case declares a port (interface)
and `src/Api` wires B's implementation into it. That keeps every feature independently testable and deletable.

## Ports

Interfaces are declared by the consumer:

- **Driven ports** (repositories, gateways, id generators) live in `UseCases/` next to the use case that needs them.
- **Driving ports** (what an endpoint needs from a use case) live in the adapter, e.g. `IHealthChecker`.

## Testing strategy

| Layer        | Test type                      | Doubles                      |
|--------------|--------------------------------|------------------------------|
| Domain       | pure unit tests                | none                         |
| UseCases     | unit tests                     | hand-written fakes for ports |
| Adapters     | `TestServer`, integration      | stub ports / real infra      |
| Module       | wiring smoke test              | none                         |
| Api          | `WebApplicationFactory`, route is wired | none                |
| Architecture | structure and doc rules        | none                         |

All code is written test-first: RED → GREEN → REFACTOR. See `.claude/skills/tdd/SKILL.md`.

## Decisions

| Decision | Why |
|----------|-----|
| Minimal APIs | Small endpoints live inside their feature's adapter, without controller discovery. |
| One project per feature, layers as folders | Project references keep features apart at compile time without four projects per feature. |
| Layer rules checked with Roslyn's semantic model | Catches fully qualified names, not only `using` lines, with no architecture-testing library. |
| No comments in C# code | Forces intention-revealing names; the why lives in reviewed docs. |
| Consumer-defined interfaces | Smallest possible ports, no shared "interfaces" project. |
| Warnings as errors and central package versions | One place decides quality level and versions. |
| Hand-written fakes over mocking frameworks | Tests read like the domain; no extra dependency. |
