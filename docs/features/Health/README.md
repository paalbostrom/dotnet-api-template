# Health

> Status: Done

## What

`GET /health` returns `200` with `{"status":"up","version":"<version>"}` when the API is able to serve requests,
and `503` when the health check fails.

## Why

Load balancers, container orchestrators and uptime monitors need a cheap, unauthenticated endpoint to decide whether
to route traffic to an instance and to know which build is running. Without it, broken instances keep receiving traffic
and deployments cannot be verified. It is also the reference feature that shows how every other feature is built.

## Use cases

| Use case | Input | Output | Business rules | Errors |
|----------|-------|--------|----------------|--------|
| `CheckHealth` | none | `ServiceStatus` | State is `up`; version is the configured build version, `unknown` when empty | none today; any future error maps to `503` |

## Acceptance criteria

1. **Given** the API runs with version `1.2.3`, **when** a client calls `GET /health`, **then** it gets `200`, `Content-Type: application/json` and `{"status":"up","version":"1.2.3"}`.
2. **Given** no version is configured at domain level, **when** a status is created, **then** the version is `unknown`.
3. **Given** the health check fails, **when** a client calls `GET /health`, **then** it gets `503`.

## Architecture

```mermaid
flowchart LR
    client([Load balancer / monitor]) -->|"GET /health"| handler["Adapters/Http<br/>HealthEndpoint"]
    handler -->|IHealthChecker port| checker["Adapters/Http<br/>HealthChecker"]
    checker --> uc["UseCases<br/>CheckHealth"]
    uc --> dom["Domain<br/>ServiceStatus"]
    module["HealthModule<br/>AddHealth · MapHealth"] -.wires.-> handler
    module -.wires.-> checker
    module -.wires.-> uc
    api["src/Api"] --> module
```

## HTTP contract

| Method | Path | Request | Responses |
|--------|------|---------|-----------|
| GET | `/health` | none | `200` `{"status":"up","version":"1.2.3"}` · `503` empty body |

## Decisions

| Decision | Why |
|----------|-----|
| Version injected from config, not read in the use case | Use cases must not depend on platform; keeps it a pure unit test. |
| `IHealthChecker` interface defined in the HTTP adapter | Consumer-defined port lets the endpoint be tested with a stub. |
| `ExecuteAsync` is asynchronous even though nothing is awaited yet | Dependency checks (database, queues) will be added here without changing the contract. |

## Test list

- [x] Domain: `ServiceStatus` is up with given version
- [x] Domain: empty version becomes `unknown`
- [x] UseCases: `CheckHealth` reports up with configured version
- [x] Adapters/Http: `200` JSON body with status and version
- [x] Adapters/Http: `503` when check fails
- [x] module: `HealthModule` exposes `/health`
- [x] Api: `/health` is wired
