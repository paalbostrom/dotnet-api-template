# Features

Every feature has a doc in `docs/features/<Feature>/README.md` created from `docs/templates/feature.md`
**before** any code exists. `tests/Architecture.Tests` fails if a feature folder has no doc, or if the doc is missing
What, Why, Use cases, Acceptance criteria, Architecture or a mermaid diagram.

| Feature | What | Use cases | Status |
|---------|------|-----------|--------|
| [Health](Health/README.md) | Liveness and build version for load balancers and monitors | `CheckHealth` | Done |

```mermaid
flowchart LR
    api["src/Api"] --> health["Health"]
```
