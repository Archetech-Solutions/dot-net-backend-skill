# Agent instructions

This repository holds the `dotnet-ddd-scaffold` skill and its installer. These instructions are for changing the repository. To use the skill in a .NET project, read `dotnet-ddd-scaffold/SKILL.md`.

Before you change anything, read these files in order:

1. `context/project-overview.md`
2. `context/architecture.md`
3. `context/code-standards.md`
4. `context/ai-workflow-rules.md`
5. `context/progress-tracker.md`

Every change goes through a branch and a pull request: branch, then `dev`, then `uat`, then `main`. Only the repository owner merges. The details are in `context/ai-workflow-rules.md`.

Then open the spec the progress tracker names as current, in `context/feature-specs/`. Update `context/progress-tracker.md` after every change that affects a spec's status or records a decision.
