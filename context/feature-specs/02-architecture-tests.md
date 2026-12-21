# 02: architecture tests

Read `AGENTS.md` before starting.

## Goal

A generated solution's architecture tests fail when a forbidden layer reference is added to Core or Application.

## Problem

`ArchitectureTests.cs` checks Core (line 25) and Application (line 43) with `HaveDependencyOnAll`. That matches only a type that depends on every listed project, so a single forbidden reference passes. The Infrastructure rule (line 120) uses the same call but lists one project, so it works.

## Decisions

The user has to choose: the Application test lists Infrastructure as forbidden, while `SKILL.md` and `references/project-references.md` say Application references Infrastructure. Either remove Infrastructure from the test's list or stop Application code from using it.

## Files

- `dotnet-ddd-scaffold/templates/base/__SOLUTION__.Tests/Architecture/ArchitectureTests.cs`

## Implementation

1. Record the decision above in the tracker.
2. Change the calls on lines 25 and 43 to `HaveDependencyOnAny`, and apply the decision to the Application list.

## Out of scope

The other rules in the file.

## Checks

- [ ] Generator checks in `ai-workflow-rules.md` pass
- [ ] A planted reference from Core to Application makes the Core test fail, and removing it makes the test pass
- [ ] A planted reference from Application to Api makes the Application test fail, and removing it makes the test pass
