# .NET API template

A harness for building an ASP.NET Core HTTP API with **clean component architecture**, **strict TDD** and
**agent-driven feature work**.

## Principles

1. Every feature starts with **What** and **Why**, written in `docs/features/<Feature>/README.md` before any code.
2. Every line of code is written **RED → GREEN → REFACTOR**.
3. Each feature is a component that owns its use cases: `Domain → UseCases → Adapters → Module`.
4. **No comments in code.** The why and the architecture diagrams live in `docs/`.

## Requirements

.NET 10 SDK and `python3`.

## Start a project from this template

```bash
cp -r dotnet-api-template my-api && cd my-api
find . -type d \( -name bin -o -name obj \) -prune -exec rm -rf {} +
grep -rl 'ApiTemplate' --include='*.cs' --include='*.csproj' --include='*.md' . | xargs sed -i 's/ApiTemplate/MyApi/g'
mv ApiTemplate.slnx MyApi.slnx
git init
dotnet restore
dotnet format
dotnet build
dotnet test
python3 -m unittest discover -s .claude/hooks
```

## Build a feature

In Claude Code, from the project root:

```
/feature Orders: customers can place an order for products in their cart
```

The agent will:

1. Ask for the **Why** if you did not give one.
2. Write `docs/features/Orders/README.md` with use cases, acceptance criteria, a mermaid diagram and a test list, and ask you to confirm.
3. Build every test-list item with a RED → GREEN → REFACTOR cycle, inside-out.
4. Wire the feature in `src/Api/Program.cs`, run the checks, and get a review from the `architecture-reviewer` agent.
5. Update the docs index.

Use `/tdd <behaviour or bug>` for smaller changes.

## Review a change

```
/pr-review 12
```

Takes a PR number, a branch name, or nothing for local changes. It checks test cases, docs and architecture and reports one verdict.

## How the rules are enforced

| Rule | Enforced by |
|------|-------------|
| Feature doc with non-empty What and Why before feature code | `.claude/hooks/guard.py` (blocks the write) |
| Test file in the matching test folder before production code | `.claude/hooks/guard.py` |
| No comments in C# code | `.claude/hooks/guard.py` and `tests/Architecture.Tests` |
| Dependency rule between layers and features | `tests/Architecture.Tests` |
| Namespaces match folders; features are in the solution and referenced by the API | `tests/Architecture.Tests` |
| Every feature doc has What, Why, Use cases, Acceptance criteria, Architecture and a mermaid diagram | `tests/Architecture.Tests` |
| Formatting and analyzer warnings | `dotnet format --verify-no-changes`, `dotnet build` |
| Red-green-refactor discipline | `AGENTS.md`, `/tdd` and `/feature` skills |

## Layout

```
src/Api/                    entrypoint and composition root
src/Platform/               settings, shared infrastructure
src/Features/<Feature>/     Domain/ UseCases/ Adapters/ <Feature>Module.cs
tests/<Feature>.Tests/      mirrors the feature's folders
tests/Architecture.Tests/   architecture, docs and no-comment rules as tests
docs/architecture.md        overall architecture, dependency rule, decisions
docs/features/              one doc per feature: What, Why, diagram, decisions
docs/templates/feature.md   template for new feature docs
.claude/                    skills, agents, hooks
AGENTS.md / CLAUDE.md       agent rules
```

## Commands

Check a change. All four must pass:

```bash
dotnet format --verify-no-changes
dotnet build
dotnet test
python3 -m unittest discover -s .claude/hooks
```

Run and try the API. `API_VERSION` sets the reported version:

```bash
dotnet run --project src/Api
curl localhost:8080/health
```

Collect test coverage:

```bash
dotnet test --collect:"XPlat Code Coverage"
```

Outside `dotnet run`, which uses `launchSettings.json`, set the listen address with `ASPNETCORE_URLS`.
