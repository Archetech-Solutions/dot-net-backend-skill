# 03: check in the real agents

Read `AGENTS.md` before starting.

## Goal

Each agent finds the installed skill and uses it from an ordinary request.

## Decisions

The user has to supply a Paperclip company ID.

## Implementation

1. Install into the real folders for Claude Code, Codex and Hermes.
2. Import into Paperclip and attach the skill to one agent.
3. In each agent, start a new session and ask for a solution named `Contoso.Orders` in an empty folder.
4. Correct the README where an agent behaves differently.

## Checks

- [ ] Claude Code lists the skill and generates the solution
- [ ] Codex lists the skill and generates the solution
- [ ] Hermes lists the skill and generates the solution
- [ ] Paperclip shows the skill on the agent, and the agent generates the solution
