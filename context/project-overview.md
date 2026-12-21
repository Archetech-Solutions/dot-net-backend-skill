# Project overview

A skill that lets a coding agent create and extend .NET 8 backends in one house standard: domain-driven design, Clean Architecture, CQRS with MediatR, Entity Framework Core, and domain events with optional RabbitMQ. It runs in Claude Code, Codex, Hermes and Paperclip.

## Goals

1. Generate a solution that builds and passes its tests without manual edits.
2. Add an integration, microservice, aggregate, RabbitMQ or a GraphQL wrapper to an existing solution without overwriting files.
3. Install into each supported agent with one command.
4. Leave values only the user knows as placeholders, and tell the user which ones are open.

## User flow

1. The user installs the skill with `install.ps1`.
2. The user asks their agent for a solution or an addition to one.
3. The agent asks for missing values and runs `scripts/scaffold.ps1`.
4. The agent writes the domain code by hand, following `references/coding-standards.md`.
5. The user fills in the placeholders.

## In scope

- The generator, templates and reference documents in `dotnet-ddd-scaffold/`
- `install.ps1` and the README

## Out of scope

- Front-end code
- Deployment pipelines for generated solutions
- Upgrading the .NET version or packages of the generated code, unless a spec says so

## Success criteria

- Every scaffold mode finishes, and the combined solution builds with 0 errors and passes its tests.
- The base host and an integration host start in Development.
- An installed copy matches the repository's skill folder file for file.
