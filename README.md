# dot-net-backend-skill

Agent skills for .NET work. They run in Claude Code, Codex, Hermes and Paperclip.

| Skill | What it does |
|---|---|
| [dotnet-ddd-scaffold](dotnet-ddd-scaffold/SKILL.md) | Creates and extends .NET 8 DDD / Clean Architecture solutions in one house standard: new solutions, integrations, microservices, aggregates, RabbitMQ and GraphQL wrappers. It also holds the coding rules for those projects. |

## Install

You need [PowerShell 7](https://learn.microsoft.com/powershell/scripting/install/installing-powershell), Git, and the .NET 8 SDK or newer.

Clone the repository once:

```powershell
git clone https://github.com/Archetech-Solutions/dot-net-backend-skill.git "$HOME/dot-net-backend-skill"
```

Then run the line for your agent.

Claude Code:

```powershell
& "$HOME/dot-net-backend-skill/install.ps1" -Agent claude
```

Codex:

```powershell
& "$HOME/dot-net-backend-skill/install.ps1" -Agent codex
```

Hermes:

```powershell
& "$HOME/dot-net-backend-skill/install.ps1" -Agent hermes
```

Claude Code, Codex and Hermes together:

```powershell
& "$HOME/dot-net-backend-skill/install.ps1" -Agent all
```

Paperclip, using your own company ID and agent name:

```powershell
& "$HOME/dot-net-backend-skill/install.ps1" -Agent paperclip -CompanyId "<company-id>" -PaperclipAgent "<agent>"
```

Paperclip imports the skill from GitHub, and the installer runs its CLI through `npx`, so you also need Node.js. Leave out `-PaperclipAgent` to add the skill to the company without attaching it to an agent.

Start a new session afterwards so the agent picks up the skill.

### Where it goes

| Agent | Folder |
|---|---|
| Claude Code | `~/.claude/skills/dotnet-ddd-scaffold` |
| Codex | `~/.agents/skills/dotnet-ddd-scaffold` |
| Hermes | `%LOCALAPPDATA%\hermes\skills\dotnet-ddd-scaffold` on Windows, otherwise `~/.hermes/skills/dotnet-ddd-scaffold` |
| Paperclip | the company's skill library |

The installer follows `CLAUDE_CONFIG_DIR` and `HERMES_HOME` if you set them. To give a single repository the skill, copy the `dotnet-ddd-scaffold` folder into its `.claude/skills` (Claude Code) or `.agents/skills` (Codex).

## Update

```powershell
git -C "$HOME/dot-net-backend-skill" pull
```

Run the install line again after pulling. It replaces the installed copy, including any edits you made there.

## Use

Ask your agent, for example:

> Use the dotnet-ddd-scaffold skill to create Contoso.Orders in D:\src with a Inventory integration.

It asks for the administrator's email. Other values it can't know, such as tenant IDs and the Key Vault address, stay as [placeholders](dotnet-ddd-scaffold/SKILL.md#placeholders) for you to fill in.

EF Core migrations also need `dotnet-ef`:

```powershell
dotnet tool install --global dotnet-ef
```

The scaffold script has been tested on Windows only.

## Change this repository with an agent

[AGENTS.md](AGENTS.md) tells the agent which files in [context/](context/progress-tracker.md) to read. Work is split into numbered specs, and the progress tracker records what is done, what is next and what has been decided.

To pick up where the last session stopped:

> Read AGENTS.md, then continue with the current spec in the progress tracker.

To run one spec:

> Read context/feature-specs/02-architecture-tests.md, mark it in progress in the progress tracker, and implement it exactly as specified. Run its checks and record the results.

To add work, ask the agent to write a new spec from [the template](context/feature-specs/00-template.md) and read it before you approve it.

## Third-party code

Part of the templates is derived from the Stateless library, which is licensed under Apache 2.0. See [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
