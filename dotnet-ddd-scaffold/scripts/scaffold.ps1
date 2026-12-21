<#
.SYNOPSIS
    Scaffolds .NET solutions in the house standard.

.EXAMPLE
    # New solution (base 11 projects) in D:\src\Contoso.Orders
    ./scaffold.ps1 -Mode new -Solution Contoso.Orders -Path D:\src

.EXAMPLE
    # Integration "Inventory": Core/Application/Infrastructure/Endpoints.Services/Api .Inventory
    ./scaffold.ps1 -Mode integration -Solution Contoso.Orders -Path D:\src\Contoso.Orders -Name Inventory

.EXAMPLE
    # Microservice "Notifications": same layers, host = Api.Microservices.Notifications
    ./scaffold.ps1 -Mode microservice -Solution Contoso.Orders -Path D:\src\Contoso.Orders -Name Notifications

.EXAMPLE
    # Aggregate "Employee" inside integration Inventory (omit -Target for the base projects)
    ./scaffold.ps1 -Mode aggregate -Solution Contoso.Orders -Path D:\src\Contoso.Orders -Name Employee -Target Inventory

.EXAMPLE
    # RabbitMQ add-on, wired into the base Api and/or one integration
    ./scaffold.ps1 -Mode rabbitmq -Solution Contoso.Orders -Path D:\src\Contoso.Orders -Target Inventory

.EXAMPLE
    # GraphQL wrapper around integration Catalog.GraphQL: *.Catalog.GraphQL.Wrapper projects + resource Product (query by id + create)
    ./scaffold.ps1 -Mode graphql-wrapper -Solution Contoso.Orders -Path D:\src\Contoso.Orders -Name Catalog.GraphQL -Id CatalogGraphQl -Resource Product
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)][ValidateSet('new', 'integration', 'microservice', 'aggregate', 'rabbitmq', 'graphql-wrapper')]
    [string]$Mode,
    [Parameter(Mandatory)][ValidatePattern('^[A-Z][A-Za-z0-9]*(\.[A-Z][A-Za-z0-9]*)*$')]
    [string]$Solution,
    # new: parent folder of the solution folder. Other modes: the solution folder.
    [string]$Path = (Get-Location).Path,
    # integration / microservice / graphql-wrapper: integration name (dots allowed, e.g. Catalog.GraphQL). aggregate: entity name.
    [string]$Name,
    # Identifier used in class names (defaults to -Name without dots, e.g. CatalogGraphQL). Only needed when creating:
    # aggregate / rabbitmq read it back from the -Target integration.
    [string]$Id,
    # aggregate / rabbitmq: integration that receives the code. Empty = base projects.
    [string]$Target,
    # aggregate: plural of -Name; graphql-wrapper: plural of -Resource (defaults to + 's').
    [string]$Plural,
    # graphql-wrapper: GraphQL type to wrap (query by id + create mutation). Run again with another -Resource to add more.
    [string]$Resource = 'Item',
    [string]$Title,
    # First administrator: seeded in the database script and in the local (Sqlite) mock identity provider. The default is a placeholder.
    [string]$AdminEmail = 'admin@example.com',
    # integration: put Core/Application/Infrastructure in *.External solution folders, no Endpoints/Api.
    [switch]$External,
    [switch]$NoBuild
)

$ErrorActionPreference = 'Stop'
$SkillRoot = Split-Path -Parent $PSScriptRoot
$Templates = Join-Path $SkillRoot 'templates'
$Utf8 = New-Object System.Text.UTF8Encoding($false)

function ConvertTo-Kebab([string]$Value) {
    $v = $Value -replace '\.', '-'
    $v = [regex]::Replace($v, '([a-z0-9])([A-Z])', '$1-$2')
    $v = [regex]::Replace($v, '([A-Z]+)([A-Z][a-z])', '$1-$2')
    return $v.ToLowerInvariant()
}

function ConvertTo-Camel([string]$Value) { return $Value.Substring(0, 1).ToLowerInvariant() + $Value.Substring(1) }

function Expand-Tokens([string]$Text, [hashtable]$Tokens) {
    # longest token first so __SOLUTION__.Api.__X__ style composites win over their parts
    foreach ($key in ($Tokens.Keys | Sort-Object Length -Descending)) { $Text = $Text.Replace($key, $Tokens[$key]) }
    return $Text
}

function Copy-Template([string]$Source, [string]$Destination, [hashtable]$Tokens) {
    # Copies a template tree, expanding tokens in folder names, file names and text content.
    Get-ChildItem -LiteralPath $Source -Recurse -File -Force | ForEach-Object {
        $relative = $_.FullName.Substring($Source.Length).TrimStart('\', '/')
        if ($relative -match '(^|[\\/])(obj|bin)[\\/]') { return }  # build output, never part of a template
        $target = Join-Path $Destination (Expand-Tokens $relative $Tokens)
        if (Test-Path -LiteralPath $target) { Write-Host "  skip (exists) $target"; return }
        New-Item -ItemType Directory -Force -Path (Split-Path -Parent $target) | Out-Null
        $text = [IO.File]::ReadAllText($_.FullName)
        [IO.File]::WriteAllText($target, (Expand-Tokens $text $Tokens), $Utf8)
    }
}

function Edit-File([string]$File, [scriptblock]$Change) {
    $text = [IO.File]::ReadAllText($File)
    $new = & $Change $text
    if ($new -ne $text) { [IO.File]::WriteAllText($File, $new, $Utf8) }
}

function Add-AtMarker([string]$File, [string]$Marker, [string]$Line) {
    # Inserts $Line above the "// <scaffold:marker>" comment, once.
    Edit-File $File {
        param($t)
        if ($t.Contains($Line.Trim())) { return $t }
        $m = [regex]::Match($t, "(?m)^([ \t]*)// <scaffold:$Marker>")
        if (-not $m.Success) { throw "Marker <scaffold:$Marker> not found in $File" }
        return $t.Insert($m.Index, $m.Groups[1].Value + $Line.Trim() + "`r`n")
    }
}

function Add-Using([string]$File, [string]$Namespace) {
    Edit-File $File { param($t) if ($t.Contains("using $Namespace;")) { $t } else { "using $Namespace;`r`n" + $t.TrimStart([char]0xFEFF) } }
}

function Invoke-Dotnet([string[]]$Arguments) {
    & dotnet @Arguments
    if ($LASTEXITCODE -ne 0) { throw "dotnet $($Arguments -join ' ') failed ($LASTEXITCODE)" }
}

function Get-SolutionFile([string]$Root) {
    $sln = Get-ChildItem -LiteralPath $Root -Filter "$Solution.sln" -File | Select-Object -First 1
    if (-not $sln) { throw "No $Solution.sln in $Root. Run -Mode new first, or point -Path at the solution folder." }
    return $sln.FullName
}

$FolderType = '{2150E333-8FDC-42A3-9474-1A3956D46DE8}'
$CSharpType = '{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}'
$NL = "`r`n"; $TAB = "`t"

function New-Guid-Upper { return '{' + [guid]::NewGuid().ToString().ToUpperInvariant() + '}' }

function New-SolutionFile([string]$Sln) {
    # Classic .sln (not .slnx). Written directly: no dependency on the SDK's
    # `dotnet new sln` defaults, which differ between SDK versions.
    $lines = @(
        'Microsoft Visual Studio Solution File, Format Version 12.00'
        '# Visual Studio Version 17'
        'VisualStudioVersion = 17.0.31903.59'
        'MinimumVisualStudioVersion = 10.0.40219.1'
        'Global'
        "${TAB}GlobalSection(SolutionConfigurationPlatforms) = preSolution"
        "${TAB}${TAB}Debug|Any CPU = Debug|Any CPU"
        "${TAB}${TAB}Release|Any CPU = Release|Any CPU"
        "${TAB}EndGlobalSection"
        "${TAB}GlobalSection(ProjectConfigurationPlatforms) = postSolution"
        "${TAB}EndGlobalSection"
        "${TAB}GlobalSection(SolutionProperties) = preSolution"
        "${TAB}${TAB}HideSolutionNode = FALSE"
        "${TAB}EndGlobalSection"
        "${TAB}GlobalSection(NestedProjects) = preSolution"
        "${TAB}EndGlobalSection"
        "${TAB}GlobalSection(ExtensibilityGlobals) = postSolution"
        "${TAB}${TAB}SolutionGuid = $(New-Guid-Upper)"
        "${TAB}EndGlobalSection"
        'EndGlobal'
    )
    [IO.File]::WriteAllText($Sln, ($lines -join $NL) + $NL, (New-Object System.Text.UTF8Encoding($true)))
}

function Add-ToSection([string]$Text, [string]$Section, [string[]]$Lines, [string]$Order) {
    $m = [regex]::Match($Text, "(?m)^\tGlobalSection\($Section\) = \w+\r?\n")
    if (-not $m.Success) {
        $g = [regex]::Match($Text, '(?m)^EndGlobal')
        $Text = $Text.Insert($g.Index, "${TAB}GlobalSection($Section) = $Order$NL${TAB}EndGlobalSection$NL")
        $m = [regex]::Match($Text, "(?m)^\tGlobalSection\($Section\) = \w+\r?\n")
    }
    $end = [regex]::Match($Text.Substring($m.Index + $m.Length), '(?m)^\tEndGlobalSection')
    return $Text.Insert($m.Index + $m.Length + $end.Index, (($Lines | ForEach-Object { "${TAB}${TAB}$_" }) -join $NL) + $NL)
}

function Add-ToSolution([string]$Sln, [string]$Root, [string]$Project, [string]$Folder) {
    $text = [IO.File]::ReadAllText($Sln)
    $relative = "$Project\$Project.csproj"
    if ($text.Contains("`"$relative`"")) { Write-Host "  $Project already in solution"; return }
    $globalAt = [regex]::Match($text, '(?m)^Global\r?$').Index
    $projectGuid = New-Guid-Upper
    $text = $text.Insert($globalAt, "Project(`"$CSharpType`") = `"$Project`", `"$relative`", `"$projectGuid`"${NL}EndProject$NL")

    # build configurations: every solution configuration maps to Debug/Release|Any CPU
    $configs = [regex]::Matches($text, '(?m)^\t\t(\S+\|[^=]+?) = ') |
        Where-Object { $_.Index -gt $text.IndexOf('GlobalSection(SolutionConfigurationPlatforms)') -and $_.Index -lt $text.IndexOf('GlobalSection(ProjectConfigurationPlatforms)') } |
        ForEach-Object { $_.Groups[1].Value.Trim() }
    $cfgLines = foreach ($c in $configs) {
        $target = if ($c -like 'Release*') { 'Release|Any CPU' } else { 'Debug|Any CPU' }
        "$projectGuid.$c.ActiveCfg = $target"
        "$projectGuid.$c.Build.0 = $target"
    }
    $text = Add-ToSection $text 'ProjectConfigurationPlatforms' $cfgLines 'postSolution'

    if ($Folder) {
        $f = [regex]::Match($text, "Project\(`"$([regex]::Escape($FolderType))`"\) = `"$([regex]::Escape($Folder))`", `"[^`"]*`", `"(\{[^}]+\})`"")
        if ($f.Success) { $folderGuid = $f.Groups[1].Value }
        else {
            $folderGuid = New-Guid-Upper
            $globalAt = [regex]::Match($text, '(?m)^Global\r?$').Index
            $text = $text.Insert($globalAt, "Project(`"$FolderType`") = `"$Folder`", `"$Folder`", `"$folderGuid`"${NL}EndProject$NL")
        }
        $text = Add-ToSection $text 'NestedProjects' @("$projectGuid = $folderGuid") 'preSolution'
    }
    [IO.File]::WriteAllText($Sln, $text, (New-Object System.Text.UTF8Encoding($true)))
    Write-Host "  + $Project$(if ($Folder) { " -> $Folder" })"
}

function Add-ProjectReference([string]$Root, [string]$From, [string]$To) {
    $file = Join-Path $Root "$From\$From.csproj"
    $line = "    <ProjectReference Include=`"..\$To\$To.csproj`" />"
    Edit-File $file {
        param($t)
        if ($t.Contains("$To.csproj")) { return $t }
        $m = [regex]::Match($t, '(?m)^\s*<ProjectReference ')
        return $t.Insert($m.Index, $line + "`r`n")
    }
}

function Get-IntegrationId([string]$Root, [string]$Integration) {
    # The id chosen when the integration was created, read from its <Id>DbContext.cs (exact casing matters in C#).
    $data = Join-Path $Root "$Solution.Infrastructure.$Integration\Data"
    if (-not (Test-Path -LiteralPath $data)) { throw "Integration $Integration not found in $Root (no $Solution.Infrastructure.$Integration)." }
    $context = Get-ChildItem -LiteralPath $data -Filter '*DbContext.cs' -File | Select-Object -First 1
    if (-not $context) { throw "No <Id>DbContext.cs in $data" }
    return $context.Name -creplace 'DbContext\.cs$', ''
}

function Assert-HasHost([string]$Root, [string]$Integration) {
    if (-not (Test-Path -LiteralPath (Join-Path $Root "$Solution.Endpoints.Services.$Integration"))) {
        throw "$Integration has no Endpoints.Services project (created with -External?). -Mode $Mode needs an integration or microservice with a host."
    }
}

$BaseTokens = @{
    '__SOLUTION__'        = $Solution
    '__ADMIN_EMAIL__'     = $AdminEmail
    '__YEAR__'            = (Get-Date).Year.ToString()
}

switch ($Mode) {
    'new' {
        $root = Join-Path $Path $Solution
        if (Test-Path -LiteralPath (Join-Path $root "$Solution.sln")) { throw "$root already holds $Solution.sln" }
        New-Item -ItemType Directory -Force -Path $root | Out-Null
        $tokens = $BaseTokens.Clone()
        $tokens['__TITLE__'] = if ($Title) { $Title } else { "$Solution API" }
        $tokens['__KEBAB__'] = ConvertTo-Kebab $Solution
        $tokens['__USER_SECRETS_ID__'] = [guid]::NewGuid().ToString()

        Copy-Template (Join-Path $Templates 'base') $root $tokens
        Copy-Template (Join-Path $Templates 'solution') $root $tokens

        New-SolutionFile (Join-Path $root "$Solution.sln")
        $sln = Get-SolutionFile $root

        foreach ($p in 'SharedKernel', 'Stateless', 'Utilities') { Add-ToSolution $sln $root "$Solution.$p" '' }
        Add-ToSolution $sln $root "$Solution.Core" 'Domain'
        Add-ToSolution $sln $root "$Solution.Application" 'Application'
        Add-ToSolution $sln $root "$Solution.Infrastructure" 'Infrastructure'
        Add-ToSolution $sln $root "$Solution.Infrastructure.IdentityProvider.AzureAd" 'Infrastructure.IdentityProvider'
        Add-ToSolution $sln $root "$Solution.Infrastructure.IdentityProvider.Sqlite" 'Infrastructure.IdentityProvider'
        Add-ToSolution $sln $root "$Solution.Api" 'Api'
        Add-ToSolution $sln $root "$Solution.Tests" 'Tests'
        Add-ToSolution $sln $root "$Solution.Integration.Tests" 'Tests'
        if (-not $PSBoundParameters.ContainsKey('AdminEmail')) { Write-Host "First administrator is the placeholder $AdminEmail. Pass -AdminEmail to set the real one." }
        Write-Host "Fill the <placeholders> in $Solution.Api/appsettings.json (keyVaultUrl, TenantId, ClientId, AppPrincipleId, Audience) before running UAT/PreProd/Production."
    }

    { $_ -in 'integration', 'microservice' } {
        if (-not $Name) { throw "-Name is required for -Mode $Mode" }
        $root = $Path
        $sln = Get-SolutionFile $root
        $xid = if ($Id) { $Id } else { $Name -replace '\.', '' }
        $tokens = $BaseTokens.Clone()
        $tokens['__X__'] = $Name
        $tokens['__XID__'] = $xid
        $tokens['__TITLE__'] = if ($Title) { $Title } else { "$Solution $Name API" }
        $tokens['__KEBAB__'] = ConvertTo-Kebab "$Solution.$Name"
        $tokens['__USER_SECRETS_ID__'] = [guid]::NewGuid().ToString()
        $hostProject = if ($Mode -eq 'microservice') { "$Solution.Api.Microservices.$Name" } else { "$Solution.Api.$Name" }
        $tokens['__SOLUTION__.Api.__X__'] = $hostProject

        $integration = Join-Path $Templates 'integration'
        $layers = @('Core', 'Application', 'Infrastructure')
        if (-not $External) { $layers += 'Endpoints.Services', 'Api' }

        # shared Endpoints.Services base project, once per solution
        if (-not $External -and -not (Test-Path -LiteralPath (Join-Path $root "$Solution.Endpoints.Services"))) {
            Copy-Template (Join-Path $Templates 'endpoints-services') $root $tokens
            Add-ToSolution $sln $root "$Solution.Endpoints.Services" 'Endpoints.Services'
        }

        foreach ($layer in $layers) {
            Copy-Template (Join-Path $integration "__SOLUTION__.$layer.__X__") (Join-Path $root (Expand-Tokens "__SOLUTION__.$layer.__X__" $tokens)) $tokens
        }

        # per-integration repository interfaces live in SharedKernel
        Copy-Template (Join-Path $Templates 'sharedkernel-repositories') (Join-Path $root "$Solution.SharedKernel\Interfaces\Repositories") $tokens
        # one connection string property per DbContext, next to the others; nothing else in DatabaseConfig changes
        Edit-File (Join-Path $root "$Solution.SharedKernel\Data\DatabaseConfig.cs") {
            param($t)
            if ($t -match "\b${xid}ConnectionString\b") { return $t }
            $m = [regex]::Match($t, '(?m)^[ \t]*public bool LogSqlCommands')
            if (-not $m.Success) { throw "LogSqlCommands not found in DatabaseConfig.cs" }
            return $t.Insert($m.Index, "    public string? ${xid}ConnectionString { get; set; }`r`n")
        }

        $suffix = if ($External) { '.External' } else { '' }
        Add-ToSolution $sln $root "$Solution.Core.$Name" "Domain$suffix"
        Add-ToSolution $sln $root "$Solution.Application.$Name" "Application$suffix"
        Add-ToSolution $sln $root "$Solution.Infrastructure.$Name" "Infrastructure$suffix"
        if (-not $External) {
            Add-ToSolution $sln $root "$Solution.Endpoints.Services.$Name" 'Endpoints.Services'
            Add-ToSolution $sln $root $hostProject $(if ($Mode -eq 'microservice') { 'Api.Microservices' } else { 'Api' })
        }
    }

    'aggregate' {
        if (-not $Name) { throw "-Name (the entity, e.g. Employee) is required for -Mode aggregate" }
        $root = $Path
        $null = Get-SolutionFile $root
        $plural = if ($Plural) { $Plural } else { "${Name}s" }
        $tokens = $BaseTokens.Clone()
        $tokens['__ENTITY__'] = $Name
        $tokens['__ENTITIES__'] = $plural
        $tokens['__ENTITYCAMEL__'] = ConvertTo-Camel $Name
        $tokens['__ENTITIESKEBAB__'] = ConvertTo-Kebab $plural
        if ($Target) {
            $xid = Get-IntegrationId $root $Target
            Assert-HasHost $root $Target
            $tokens['__CORE__'] = "$Solution.Core.$Target"
            $tokens['__APP__'] = "$Solution.Application.$Target"
            $tokens['__INFRA__'] = "$Solution.Infrastructure.$Target"
            $tokens['__ENDPOINTS__'] = "$Solution.Endpoints.Services.$Target"
            $tokens['__ENDPOINTBASE_NS__'] = "$Solution.Endpoints.Services.Controllers"
            $tokens['__ROUTES__'] = "${xid}Routes"
            $tokens['__DBCONTEXT__'] = "${xid}DbContext"
            $tokens['__REPOSITORY__'] = "I${xid}Repository"
            $tokens['__READREPOSITORY__'] = "I${xid}ReadRepository"
            $tokens['__REPOSITORY_NS__'] = "$Solution.SharedKernel.Interfaces.Repositories"
            $dbContextFile = Join-Path $root "$Solution.Infrastructure.$Target\Data\${xid}DbContext.cs"
            $routesFile = Join-Path $root "$Solution.Endpoints.Services.$Target\Controllers\${xid}Routes.cs"
        }
        else {
            $tokens['__CORE__'] = "$Solution.Core"
            $tokens['__APP__'] = "$Solution.Application"
            $tokens['__INFRA__'] = "$Solution.Infrastructure"
            $tokens['__ENDPOINTS__'] = "$Solution.Api"
            $tokens['__ENDPOINTBASE_NS__'] = "$Solution.Api.Controllers"
            $tokens['__ROUTES__'] = 'Routes'
            $tokens['__DBCONTEXT__'] = 'AppDbContext'
            $tokens['__REPOSITORY__'] = 'IRepository'
            $tokens['__READREPOSITORY__'] = 'IReadRepository'
            $tokens['__REPOSITORY_NS__'] = "$Solution.SharedKernel.Interfaces"
            $dbContextFile = Join-Path $root "$Solution.Infrastructure\Data\AppDbContext.cs"
            $routesFile = Join-Path $root "$Solution.Api\Controllers\Routes.cs"
        }
        foreach ($p in '__CORE__', '__APP__', '__INFRA__', '__ENDPOINTS__') {
            if (-not (Test-Path -LiteralPath (Join-Path $root $tokens[$p]))) { throw "Project $($tokens[$p]) not found in $root" }
        }
        Copy-Template (Join-Path $Templates 'aggregate') $root $tokens

        # DbSet for the aggregate root (only aggregate roots get a DbSet)
        Edit-File $dbContextFile {
            param($t)
            if ($t.Contains("DbSet<$Name> ")) { return $t }
            $t = "using $($tokens['__CORE__']).${Name}Aggregate;`r`n" + $t.TrimStart([char]0xFEFF)
            $m = [regex]::Match($t, '(?m)^[ \t]*#region Tables[^\n]*\n')
            if (-not $m.Success) { throw "#region Tables not found in $dbContextFile" }
            return $t.Insert($m.Index + $m.Length, "`r`n    public DbSet<$Name> $plural => Set<$Name>();`r`n")
        }
        # route constant
        Edit-File $routesFile {
            param($t)
            if ($t -match "const string $plural ") { return $t }
            $i = $t.LastIndexOf('}')
            return $t.Insert($i, "    public const string $plural = `$`"{ApiPrefix}/$($tokens['__ENTITIESKEBAB__'])`";`r`n")
        }
        Write-Host "Aggregate $Name added. Next: add a migration (see references/infrastructure-data.md)."
    }

    'rabbitmq' {
        $root = $Path
        $sln = Get-SolutionFile $root
        $project = "$Solution.Infrastructure.Events.RabbitMQ"
        if ($Target) {
            $xid = Get-IntegrationId $root $Target
            Assert-HasHost $root $Target
        }
        if (-not (Test-Path -LiteralPath (Join-Path $root $project))) {
            Copy-Template (Join-Path $Templates 'rabbitmq') $root $BaseTokens
            Add-ToSolution $sln $root $project 'Events'
        }
        if ($Target) {
            $consumer = "$Solution.Endpoints.Services.$Target"
            $di = Join-Path $root "$consumer\${xid}ServiceCollectionExtensions.cs"
            $hostProject = "$Solution.Api.$Target", "$Solution.Api.Microservices.$Target" |
                Where-Object { Test-Path -LiteralPath (Join-Path $root $_) } | Select-Object -First 1
        }
        else {
            $consumer = "$Solution.Api"
            $hostProject = $consumer
            $di = Join-Path $root "$consumer\ServiceCollectionExtensions.cs"
        }
        Add-ProjectReference $root $consumer $project
        Add-AtMarker $di 'config-options' '        services.Configure<RabbitMQConfiguration>(builder.Configuration.GetSection(RabbitMQConfiguration.SectionName));'
        Add-AtMarker $di 'register-services' '        services.AddRabbitMQInfrastructureServices();'
        Add-Using $di "$Solution.Infrastructure.Events.RabbitMQ"
        # placeholder section; the name must match RabbitMQConfiguration.SectionName
        Edit-File (Join-Path $root "$hostProject\appsettings.json") {
            param($t)
            if ($t.Contains('"RabbitMQConfigurations"')) { return $t }
            $m = [regex]::Match($t, '^\s*\{\r?\n')
            return $t.Insert($m.Index + $m.Length, "  `"RabbitMQConfigurations`": {`r`n    `"Host`": `"<rabbitmq-host>`",`r`n    `"Port`": 5672,`r`n    `"Username`": `"<rabbitmq-username>`",`r`n    `"Password`": `"`"`r`n  },`r`n")
        }
        Write-Host "RabbitMQ wired into $consumer. Fill the 'RabbitMQConfigurations' section in $hostProject/appsettings.json (password in Key Vault / user secrets)."
    }

    'graphql-wrapper' {
        if (-not $Name) { throw "-Name is required (the GraphQL integration being wrapped, e.g. Catalog.GraphQL)" }
        $root = $Path
        $null = Get-SolutionFile $root
        # -Id is the class-name prefix of the wrapped API (e.g. CatalogGraphQl); the wrapper id adds "Wrapper".
        $wrapper = "$Name.Wrapper"
        $gql = if ($Id) { $Id } else { $Name -replace '\.', '' }
        $xid = "${gql}Wrapper"
        if (-not (Test-Path -LiteralPath (Join-Path $root "$Solution.Core.$wrapper"))) {
            & $PSCommandPath -Mode integration -Solution $Solution -Path $root -Name $wrapper -Id $xid -Title $Title -AdminEmail $AdminEmail -NoBuild
        }
        $resources = if ($Plural) { $Plural } else { "${Resource}s" }
        $tokens = $BaseTokens.Clone()
        $tokens['__X__'] = $wrapper
        $tokens['__XID__'] = $xid
        $tokens['__GQLID__'] = $gql
        $tokens['__RESOURCE__'] = $Resource
        $tokens['__RESOURCES__'] = $resources
        $tokens['__RESOURCECAMEL__'] = ConvertTo-Camel $Resource
        Copy-Template (Join-Path $Templates 'graphql-wrapper') $root $tokens

        # Infrastructure: typed HttpClient per resource, wrapper registration once
        $gqlDi = Join-Path $root "$Solution.Infrastructure.$wrapper\${xid}GraphQlServiceCollectionExtensions.cs"
        Add-AtMarker $gqlDi 'graphql-clients' "        services.AddHttpClient<I${gql}${Resource}ApiExternalService, ${gql}${Resource}ApiExternalService>(ConfigureGraphQlClient);"
        Add-AtMarker (Join-Path $root "$Solution.Infrastructure.$wrapper\${xid}ServiceCollectionExtensions.cs") 'external-services' "        services.Add${xid}GraphQlExternalServices();"

        # Endpoints: options binding + route constant
        $epDi = Join-Path $root "$Solution.Endpoints.Services.$wrapper\${xid}ServiceCollectionExtensions.cs"
        Add-AtMarker $epDi 'config-options' "        services.Configure<${xid}Configuration>(builder.Configuration.GetSection(${xid}Configuration.SectionName));"
        Edit-File (Join-Path $root "$Solution.Endpoints.Services.$wrapper\Controllers\${xid}Routes.cs") {
            param($t)
            if ($t -match "const string $resources ") { return $t }
            if ($t -notmatch 'const string GraphQl ') {
                $m = [regex]::Match($t, '(?m)^\{\r?\n')
                $t = $t.Insert($m.Index + $m.Length, "    private const string GraphQl = `"graph-ql`";`r`n")
            }
            $i = $t.LastIndexOf('}')
            return $t.Insert($i, "    public const string $resources = `$`"{ApiPrefix}/{GraphQl}/$(ConvertTo-Kebab $Resource)`";`r`n")
        }

        # appsettings of the wrapper host: placeholder section (real values go in Key Vault / user secrets)
        Get-ChildItem -LiteralPath (Join-Path $root "$Solution.Api.$wrapper") -Filter 'appsettings*.json' | ForEach-Object {
            Edit-File $_.FullName {
                param($t)
                if ($t.Contains("`"$xid`"")) { return $t }
                $m = [regex]::Match($t, '^\s*\{\r?\n')
                $section = "  `"$xid`": {`r`n    `"BaseUrl`": `"https://<graphql-host>/`",`r`n    `"GraphQlEndpoint`": `"graphql`",`r`n    `"ClientId`": `"`",`r`n    `"Username`": `"`",`r`n    `"Password`": `"`"`r`n  },`r`n"
                return $t.Insert($m.Index + $m.Length, $section)
            }
        }
        Write-Host "GraphQL resource $Resource added to $wrapper. Fill the '$xid' appsettings section (secrets in Key Vault)."
    }
}

if (-not $NoBuild) {
    $buildRoot = if ($Mode -eq 'new') { Join-Path $Path $Solution } else { $Path }
    Invoke-Dotnet @('build', (Get-SolutionFile $buildRoot), '-v', 'q', '-nologo')
}
