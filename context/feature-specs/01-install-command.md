# 01: install command

## Goal

One command installs the skill into Claude Code, Codex, Hermes or Paperclip from a clone of this repository.

## Files

- `install.ps1`: the installer
- `README.md`: install, update and use
- `.gitattributes`, `.gitignore`

## Checks

- [x] `-Agent all` installs three copies identical to the source
- [x] Running it again updates the copy and removes stale files
- [x] A folder that isn't this skill is left alone
- [x] An unknown agent, or Paperclip without `-CompanyId`, is refused
- [x] Paperclip gets the documented `import` and `agent sync` commands (tested with a stand-in for `npx`)
- [x] The generator runs from an installed copy (0 build errors, 32 tests passed)
