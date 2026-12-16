# Agent rules

These rules are non-negotiable. Hooks in `.claude/hooks/guard.py` and tests in `tests/Architecture.Tests` enforce them.

## 1. Every feature starts with What and Why

- Before any code, `docs/features/<Feature>/README.md` exists, created from `docs/templates/feature.md`.
- **What**: the observable behaviour a caller gets. **Why**: the problem, who benefits, the cost of not doing it.
- The Why comes from the user. If it is missing or vague ("we need it", "for completeness"), **stop and ask**. Never invent it.
- Use `/feature <idea>` to start or extend a feature. It drives the whole workflow below.

## 2. TDD, always: RED → GREEN → REFACTOR

- **RED**: write one small failing test. Run it. Confirm it fails *for the expected reason*. Show the failure output.
- **GREEN**: write the minimum production code to pass. Run the project's tests. All green.
- **REFACTOR**: improve names and structure with tests green. Run again.
- One behaviour per cycle. Never write production code without a failing test that demands it. This includes bug fixes:
  reproduce the bug in a test first.
- Order tests inside-out: Domain → UseCases → Adapters → module → API wiring.
- Details: `.claude/skills/tdd/SKILL.md`.

## 3. Clean component architecture

- One feature = one project `src/Features/<Feature>/` with `Domain/`, `UseCases/`, `Adapters/<Kind>/`, `<Feature>Module.cs`.
- Tests mirror it: `tests/<Feature>.Tests/` with the same folders.
- Every use case belongs to exactly one feature: `UseCases/<VerbNoun>.cs` exposing `class VerbNoun` with
  `ExecuteAsync(input, cancellationToken)`.
- Dependencies point inward only. Features never use other features. See the table in `docs/architecture.md`.
- Ports (interfaces) are declared by the consumer. Driven ports live in `UseCases/`, driving ports in the adapter.
- Shared infrastructure lives in `src/Platform/`. Composition happens in `src/Api/Program.cs`.
- Namespaces match folders: `ApiTemplate.Features.<Feature>.<Folder>`.

## 4. No comments in code

- No `//`, `/* */` or `///` comments in any `.cs` file, including tests. Generated code (`*.g.cs`, `Migrations/`) is exempt.
- Intent goes in names, small methods and test names. The why goes in the feature doc's **Why** and **Decisions** sections.

## 5. Docs are part of done

A feature is done when all of these hold:

- `docs/features/<Feature>/README.md` has What, Why, Use cases, Acceptance criteria, an Architecture mermaid diagram,
  Decisions, and a fully ticked Test list.
- `docs/features/README.md` index row and diagram are updated.
- `docs/architecture.md` is updated if a cross-cutting decision was made.
- All the checks under **Commands** pass.

## Reviews

To review a PR, branch or set of changes, follow `.claude/skills/pr-review/SKILL.md`.

## Commands

| Command | Purpose |
|---------|---------|
| `dotnet test tests/<Feature>.Tests` | fast loop during a TDD cycle |
| `dotnet test` | all tests, including architecture rules |
| `dotnet run --project src/Api` | run the API on `:8080` |
| `dotnet test --collect:"XPlat Code Coverage"` | test coverage |

**The checks.** Run all four before reporting anything done:

```bash
dotnet format --verify-no-changes
dotnet build
dotnet test
python3 -m unittest discover -s .claude/hooks
```

## Style

- .NET 10, C#, ASP.NET Core minimal APIs, the framework first. Ask before adding a package and record the why in
  Decisions. Versions live in `Directory.Packages.props`.
- Tests use the public API only. No `InternalsVisibleTo`.
- xUnit `[Theory]` when cases share one shape; otherwise one `[Fact]` per behaviour, named `Subject_behaviour`.
- Hand-written fakes, no mocking frameworks.
- Errors: domain errors as exception types or result values in `Domain/`, mapped to HTTP status in the adapter.
