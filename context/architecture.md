# Architecture

| Path | Role |
|---|---|
| `dotnet-ddd-scaffold/SKILL.md` | What the agent reads first: when to use the skill, the modes, placeholders and rules |
| `dotnet-ddd-scaffold/references/` | Detailed standards, opened only when needed |
| `dotnet-ddd-scaffold/scripts/scaffold.ps1` | The generator. Copies templates, replaces tokens, edits the `.sln` and project files |
| `dotnet-ddd-scaffold/templates/` | Source code with tokens such as `__SOLUTION__` and `__ENTITY__` |
| `install.ps1` | Copies the skill into an agent's skills folder, or imports it into Paperclip |
| `context/` | Project context, specs and progress for agents working on this repository |

## Boundaries

- Only `dotnet-ddd-scaffold/` is installed. It can't depend on anything outside that folder.
- `templates/` is the source of truth for generated code. Change it directly.
- The generator adds code to existing files only at `// <scaffold:...>` markers and in the solution, project and settings files it knows.

## Invariants

- The generator never overwrites an existing file, and running a mode again changes nothing.
- A refused command leaves no files behind.
- SharedKernel, Stateless, Utilities and the identity providers are the same in every generated solution. `SKILL.md` lists the exceptions.
- No secrets, personal details, client names or machine paths are committed. Private working files go in `.local/`, which git ignores.
- Files keep their exact bytes. `.gitattributes` turns off line-ending conversion because the templates mix LF and CRLF.
- The Stateless template folder keeps its `LICENSE` and `NOTICE` files, because the code is derived from an Apache 2.0 library.
- `main`, `uat` and `dev` are protected. `.github/workflows/branch-flow.yml` rejects a pull request from the wrong source branch. See `ai-workflow-rules.md`.
- The installer replaces only a folder it can identify as this skill.
