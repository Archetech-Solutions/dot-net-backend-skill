# AI workflow rules

## Branches

| Branch | Accepts pull requests from | Direct push |
|---|---|---|
| `main` | `uat` only | Not allowed, for anyone |
| `uat` | `dev` only | Not allowed, for anyone |
| `dev` | Any branch in this repository | Not allowed, for anyone |

Every change goes the same way, whatever its size, and that includes documentation and tracker updates:

1. Create a branch from `dev` and make the change there.
2. Open a pull request from that branch into `dev`.
3. After it is merged, open a pull request from `dev` into `uat`.
4. After that is merged, open a pull request from `uat` into `main`.

Only the repository owner, `neogiftdeveloper`, merges. Agents and everyone else open pull requests and stop there. An agent never pushes to `main`, `uat` or `dev`, never merges, and never changes the branch protection rules without the owner saying so in the conversation. If a pull request is blocked, tell the owner what blocks it and wait. The `check-source-branch` check enforces the sources, and every pull request needs it to pass. Nothing is deployed from these branches by hand.

## One unit at a time

1. Read the progress tracker and the current spec.
2. Mark the spec as in progress in the tracker.
3. Implement what the spec says, and only in the files it lists.
4. Run every check in the spec.
5. Record the result in the tracker, then stop. The user decides when the next spec starts.

If a check fails, fix that failure before anything else. A spec with a failing or skipped check isn't done; write down which check and why.

## New work

Copy `context/feature-specs/00-template.md` to the next number and fill it in with the user before changing code. Split a spec that touches the generator, the templates and the installer together.

## When to ask the user

- The spec leaves out something that changes the result.
- The work needs a file the spec doesn't list.
- The change breaks an invariant in `architecture.md`.
- Anything becomes public or leaves the machine: pushing, publishing, changing repository visibility.

Put the answer under Decisions in the tracker so it isn't asked again.

## Checks for a change to the generator or templates

1. Run `-Mode new`, `integration` and `aggregate` into an empty folder.
2. Run `dotnet build` and `dotnet test` there.
3. Start the base host and the integration host in Development. The tests don't start a host, so they miss dependency-injection errors.
