---
name: feature
description: Start or extend a feature of this .NET API. Captures What and Why, writes the feature doc with an architecture diagram, then builds every use case with strict TDD (red, green, refactor). Use whenever the user asks for new behaviour, a new endpoint, a new use case or a change to an existing feature.
---

# /feature

Input: `$ARGUMENTS`, a feature idea, or a feature name plus the change wanted.

Follow the phases in order. Do not skip a phase. Do not write C# code before Phase 3.

## Phase 1: What and Why

1. Determine the **feature name** (PascalCase noun or noun phrase, e.g. `Orders`, `CustomerProfile`).
   If the behaviour belongs to an existing folder in `src/Features/`, extend that feature instead of creating a new one.
2. Extract **What**: the observable behaviour for the caller, in one to three sentences.
3. Extract **Why**: the problem, who benefits, the cost of not doing it.
4. If What or Why is missing, vague or only restates the What, **ask the user** with AskUserQuestion. Do not guess the Why.
   Also ask about anything that changes the use case list: inputs, business rules, error cases, persistence.

## Phase 2: Feature doc

For a new feature, copy `docs/templates/feature.md` to `docs/features/<Feature>/README.md`. For an existing one, edit its doc.

Fill in:

- **What** and **Why** in the user's intent, sharpened, not changed.
- **Use cases**: one row per use case, named `VerbNoun`. Each use case belongs to this feature only.
- **Acceptance criteria**: numbered Given/When/Then, including error paths.
- **Architecture**: a mermaid diagram showing the client, adapters, use cases, domain and ports for this feature.
- **HTTP contract**, **Decisions** (with a why for each), and the ordered **Test list**: each acceptance criterion
  becomes one or more test items, ordered Domain → UseCases → Adapters → module → Api.

Show the user a short summary (What, Why, use cases, acceptance criteria) and get confirmation before Phase 3,
unless they already told you to proceed without asking.

## Phase 3: TDD per test-list item

For a new feature, create the two project files first. Replace `Orders` with the feature name. Do not use
`dotnet new`: it adds settings and packages that `Directory.*.props` already provide, which breaks the build.

`src/Features/Orders/Orders.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <RootNamespace>ApiTemplate.Features.Orders</RootNamespace>
  </PropertyGroup>

  <ItemGroup>
    <FrameworkReference Include="Microsoft.AspNetCore.App" />
    <ProjectReference Include="../../Platform/Platform.csproj" />
  </ItemGroup>

</Project>
```

`tests/Orders.Tests/Orders.Tests.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <RootNamespace>ApiTemplate.Features.Orders.Tests</RootNamespace>
  </PropertyGroup>

  <ItemGroup>
    <FrameworkReference Include="Microsoft.AspNetCore.App" />
    <PackageReference Include="Microsoft.AspNetCore.TestHost" />
    <ProjectReference Include="../../src/Features/Orders/Orders.csproj" />
  </ItemGroup>

</Project>
```

Then register them:

```bash
dotnet sln add src/Features/Orders tests/Orders.Tests
dotnet add src/Api reference src/Features/Orders
```

Create a task per test-list item. For each item, run one cycle as described in `.claude/skills/tdd/SKILL.md`:

1. **RED**: write the test in `tests/<Feature>.Tests/<Folder>/<Subject>Tests.cs`. Run `dotnet test tests/<Feature>.Tests`.
   Paste the failing line. A compile error for a missing symbol is a valid first red. Add the smallest stub that
   compiles, then confirm an assertion failure.
2. **GREEN**: the minimum code to pass. Run the tests. All pass.
3. **REFACTOR**: remove duplication, improve names, extract methods. Run the tests. All pass.
4. Tick the item in the doc's Test list.

Layer guidance:

- `Domain/`: entities, value objects, invariants, domain errors. No framework namespaces.
- `UseCases/<VerbNoun>.cs`: `class VerbNoun(ports)` with `ExecuteAsync(input, cancellationToken)`.
  Declare driven ports as interfaces here. Test them with hand-written fakes.
- `Adapters/Http/`: endpoint with a consumer-defined interface for the use case, request/response records,
  error-to-status mapping. Test with `TestServer`, as in `HealthEndpointTests`.
- `Adapters/<Tech>/`: implements use case ports. Integration-test against the real thing when it is cheap.
- `<Feature>Module.cs`: `Add<Feature>()` registers services, `Map<Feature>()` maps endpoints. One smoke test.
- `src/Api/Program.cs`: call both. Add the route to `Every_feature_is_wired` in `tests/Api.Tests` first, so it fails.

## Phase 4: Verify and review

1. Run the checks in `AGENTS.md`. Fix anything red with a new TDD cycle, not with a direct edit.
2. Launch the `architecture-reviewer` agent on the feature. Fix every finding with a TDD cycle.

## Phase 5: Docs are done

- Set `Status: Done` in the feature doc. Every Test list item is ticked.
- Update the table and diagram in `docs/features/README.md`.
- Update `docs/architecture.md` Decisions if a cross-cutting decision was made.
- Report to the user: what was built, the why, the test count, and the result of the checks.
