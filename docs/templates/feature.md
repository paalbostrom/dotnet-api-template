# <Feature name>

> Status: Draft | In progress | Done

## What

<!-- One to three sentences. The observable behaviour a caller gets. No implementation details. -->

## Why

<!-- The problem this solves, who benefits, and what happens if we do not build it. Must come from the user, never invented. -->

## Use cases

| Use case | Input | Output | Business rules | Errors |
|----------|-------|--------|----------------|--------|
| `VerbNoun` | | | | |

## Acceptance criteria

1. **Given** … **when** … **then** …

## Architecture

```mermaid
flowchart LR
    client([Client]) -->|"VERB /path"| handler["Adapters/Http<br/>Endpoint"]
    handler --> uc["UseCases<br/>VerbNoun"]
    uc --> dom["Domain<br/>Entity"]
    uc -->|port| repo[["IRepository"]]
    adapter["Adapters/&lt;Tech&gt;"] -.implements.-> repo
```

## HTTP contract

| Method | Path | Request | Responses |
|--------|------|---------|-----------|
| | | | |

## Decisions

| Decision | Why |
|----------|-----|
| | |

## Test list

<!-- Ordered inside-out. Tick each item when its RED → GREEN → REFACTOR cycle is complete. -->

- [ ] Domain: …
- [ ] UseCases: …
- [ ] Adapters/Http: …
- [ ] module: wiring
- [ ] Api: route is wired
