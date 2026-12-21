# AI workflow rules

## Branches

| Branch | Accepts pull requests from | Direct push |
|---|---|---|
| `main` | `uat` only | Not allowed, for anyone |
| `uat` | `dev` only | Not allowed, for anyone |
| `dev` | Any branch in this repository | Not allowed, for anyone |

Work on a branch cut from `dev`, open a pull request into `dev`, then promote with a pull request from `dev` to `uat` and from `uat` to `main`. The `check-source-branch` check enforces the sources, and every pull request needs the check for its target branch to pass. Nothing is deployed from these branches by hand.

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
