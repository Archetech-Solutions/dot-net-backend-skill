# Progress tracker

Update this file after every change that affects a spec's status or records a decision.

## Now

- Current spec: none. The user picks the next one
- Next step: choose between specs 02 and 03

## Specs

| Spec | Status |
|---|---|
| [01 install command](feature-specs/01-install-command.md) | Done |
| [02 architecture tests](feature-specs/02-architecture-tests.md) | Waiting for the user: may Application use Infrastructure |
| [03 check in the real agents](feature-specs/03-live-agent-check.md) | Not started |

## Not tested

- A real Key Vault and Azure sign-in
- A live RabbitMQ broker or GraphQL service
- Any of the four agents picking up the skill from a request
- The scaffold script on macOS or Linux

## Decisions

| Date | Decision |
|---|---|
| 2026-12-21 | The user supplies personal and environment values. Generated code holds placeholders. |
| 2026-12-21 | Commits use the user's identity, with no AI attribution. |
| 2026-12-21 | The repository is public. No client, employer or internal system names go into any file or commit message. |
| 2026-12-21 | `templates/` is the source of truth. Template changes are made there directly. |
| 2026-12-21 | Work is tracked with context files and numbered specs, after [this JavaScript Mastery video](https://www.youtube.com/watch?v=14RP8liACqo). Its UI context file is left out because this repository has no UI. |
| 2026-12-21 | The Stateless template folder carries the Apache 2.0 licence and a notice. Other shared folders have not been checked for third-party origins. |
| 2026-12-21 | `main`, `uat` and `dev` are protected: pull requests only, no direct pushes even for admins. `main` takes pull requests from `uat`, `uat` from `dev`, `dev` from any branch. |
| 2026-12-21 | Every change goes branch, then `dev`, then `uat`, then `main`, each by pull request. Only the owner can merge into those branches, and the owner merges. Agents never merge. GitHub does not let an author approve their own pull request, so the owner's merge is the review. |
