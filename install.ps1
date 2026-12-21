#requires -Version 7
<#
.SYNOPSIS
    Installs the dotnet-ddd-scaffold skill for Claude Code, Codex, Hermes or Paperclip.

.EXAMPLE
    ./install.ps1 -Agent claude
.EXAMPLE
    ./install.ps1 -Agent claude,codex,hermes
.EXAMPLE
    ./install.ps1 -Agent all
.EXAMPLE
    ./install.ps1 -Agent paperclip -CompanyId <company-id> -PaperclipAgent <agent>
#>
[CmdletBinding()]
param(
    # claude, codex, hermes, paperclip, or all (claude, codex and hermes, plus paperclip when -CompanyId is given)
    [Parameter(Mandatory)][string[]]$Agent,
    # Paperclip: the company that receives the skill
    [string]$CompanyId,
    # Paperclip: agent to attach the skill to (id or shortname). Without it, the skill is only added to the company.
    [string]$PaperclipAgent,
    # Paperclip: where it imports the skill from
    [string]$PaperclipSource = 'Archetech-Solutions/dot-net-backend-skill/dotnet-ddd-scaffold'
)

$ErrorActionPreference = 'Stop'
$Skill = 'dotnet-ddd-scaffold'
$Source = Join-Path $PSScriptRoot $Skill
if (-not (Test-Path -LiteralPath (Join-Path $Source 'SKILL.md'))) { throw "$Source has no SKILL.md. Run install.ps1 from a full clone of the repository." }

# "pwsh -File install.ps1 -Agent a,b" passes one string, so split on commas
$agents = @($Agent -split ',' | ForEach-Object { $_.Trim().ToLowerInvariant() } | Where-Object { $_ })
$known = 'claude', 'codex', 'hermes', 'paperclip', 'all'
$unknown = @($agents | Where-Object { $_ -notin $known })
if ($unknown) { throw "Unknown agent: $($unknown -join ', '). Use $($known -join ', ')." }
if ($agents -contains 'all') { $agents = @('claude', 'codex', 'hermes') + $(if ($CompanyId) { 'paperclip' }) }
$agents = @($agents | Select-Object -Unique)
if ($agents -contains 'paperclip' -and -not $CompanyId) { throw 'Paperclip needs -CompanyId.' }

function Get-SkillsFolder([string]$Name) {
    switch ($Name) {
        'claude' { return Join-Path ($env:CLAUDE_CONFIG_DIR ? $env:CLAUDE_CONFIG_DIR : (Join-Path $HOME '.claude')) 'skills' }
        'codex' { return Join-Path $HOME '.agents' 'skills' }
        'hermes' {
            if ($env:HERMES_HOME) { return Join-Path $env:HERMES_HOME 'skills' }
            # the Windows installer puts Hermes in %LOCALAPPDATA%\hermes
            if ($IsWindows -and (Test-Path -LiteralPath (Join-Path $env:LOCALAPPDATA 'hermes'))) { return Join-Path $env:LOCALAPPDATA 'hermes' 'skills' }
            return Join-Path $HOME '.hermes' 'skills'
        }
    }
}

function Install-Copy([string]$Name) {
    $folder = Get-SkillsFolder $Name
    $target = Join-Path $folder $Skill
    $existing = Get-Item -LiteralPath $target -Force -ErrorAction SilentlyContinue
    if ($existing) {
        if ($existing.LinkType) { throw "$target is a link to $($existing.Target). Remove the link first, then run this again." }
        $manifest = Join-Path $target 'SKILL.md'
        if (-not (Test-Path -LiteralPath $manifest) -or -not (Select-String -LiteralPath $manifest -Pattern "^name: $Skill\s*$" -Quiet)) {
            throw "$target exists but isn't this skill. Nothing was changed."
        }
    }

    # copy first and swap after, so a failed copy leaves the installed version alone
    $staging = Join-Path $folder ".$Skill.new"
    New-Item -ItemType Directory -Force -Path $folder | Out-Null
    if (Test-Path -LiteralPath $staging) { Remove-Item -LiteralPath $staging -Recurse -Force }
    Copy-Item -LiteralPath $Source -Destination $staging -Recurse -Force
    Get-ChildItem -LiteralPath $staging -Recurse -Directory -Force | Where-Object { $_.Name -in 'obj', 'bin' } | Sort-Object { $_.FullName.Length } -Descending | ForEach-Object { Remove-Item -LiteralPath $_.FullName -Recurse -Force -ErrorAction Ignore }
    if ($existing) { Remove-Item -LiteralPath $target -Recurse -Force }
    Move-Item -LiteralPath $staging -Destination $target
    Write-Host "${Name}: $($existing ? 'updated' : 'installed') $target"
}

function Invoke-Paperclip([string[]]$Arguments) {
    & npx paperclipai skills @Arguments
    if ($LASTEXITCODE -ne 0) { throw "paperclipai skills $($Arguments -join ' ') failed ($LASTEXITCODE)" }
}

foreach ($name in $agents) {
    if ($name -ne 'paperclip') { Install-Copy $name; continue }
    if (-not (Get-Command npx -ErrorAction SilentlyContinue)) { throw 'Paperclip needs Node.js (npx was not found).' }
    Invoke-Paperclip @('import', $PaperclipSource, '--company-id', $CompanyId)
    if ($PaperclipAgent) { Invoke-Paperclip @('agent', 'sync', $PaperclipAgent, '--skill', $Skill, '--mode', 'add', '--company-id', $CompanyId) }
    Write-Host "paperclip: imported into company $CompanyId$($PaperclipAgent ? " and attached to $PaperclipAgent" : '')"
}
Write-Host 'Start a new session in each agent to load the skill.'
