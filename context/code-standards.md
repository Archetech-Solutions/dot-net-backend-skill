# Code standards

## Generated .NET code

`dotnet-ddd-scaffold/references/coding-standards.md` is the standard. Don't repeat its rules here.

## PowerShell

- PowerShell 7, with `$ErrorActionPreference = 'Stop'`.
- Check all input before writing the first file.
- Use `-LiteralPath` for paths that come from the user or the file system.
- Error messages say what is wrong and what to do about it.

## Documentation

- Write in plain sentences. Run the humanizer skill on new text where it is available.
- Use relative links and check that they resolve.
- Don't mention a specific agent inside `dotnet-ddd-scaffold/`, because four agents read it.

## Commits

- Commit under the user's own git identity, on GitHub and Azure DevOps.
- Don't add an AI co-author line or a "generated with" line to commits or pull requests.
- One spec per commit or pull request.
