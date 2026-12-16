---
name: tdd
description: Strict red-green-refactor loop for any C# code change in this repo, including bug fixes and refactors. Use for every change to a .cs file.
---

# /tdd: Red → Green → Refactor

Input: `$ARGUMENTS`, the behaviour to add or the bug to fix.

## The loop

Repeat for each behaviour, one at a time:

### RED

1. Write **one** test for the next smallest behaviour, in the matching folder of the test project, using the public API.
2. Name it after the behaviour: `Subject_behaviour`, e.g. `Place_order_rejects_empty_cart`.
3. Arrange, act, assert, separated by blank lines. No comments.
4. Run `dotnet test tests/<Project>.Tests --filter <TestName>`.
5. Confirm it fails **for the expected reason**. Show the failing line. If it passes, the test is wrong or the
   behaviour exists already. Fix the test before going on.

### GREEN

1. Write the **minimum** production code that makes the test pass. Hard-coding is fine if the test list will force generalisation later.
2. Run the project's tests. **All** must pass, not just the new one.

### REFACTOR

1. With tests green, remove duplication and improve names, function size and structure, in tests too.
2. No new behaviour during refactor.
3. Run the project's tests again. Still all green.

## Rules

- No production code without a failing test that requires it.
- Never edit a test to make it pass unless the test itself was wrong; say so explicitly when you do.
- Bug fix: first a test that reproduces the bug (RED), then the fix.
- Keep cycles small, a few minutes each. If GREEN takes long, revert to RED and pick a smaller test.
- Run the checks in `AGENTS.md` at the end of a set of cycles.
- No comments in code. If you feel the need for one, rename or extract a function instead, and put the why in the feature doc.

## Report format per cycle

```
RED      Place_order_rejects_empty_cart: PlaceOrderTests.cs:24: Assert.Throws() Failure
GREEN    Passed! 7 of 7 in Orders.Tests
REFACTOR extracted ValidateCart, passed
```
