param(
    [string]$Root = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
)

$ErrorActionPreference = 'Stop'
$findings = New-Object System.Collections.Generic.List[string]

$ignoredPathPattern = '\\(\.git|bin|obj|wwwroot\\lib|wwwroot\\uploads)\\'
$allowedEmptyValues = @('', '__SET_BY_ENVIRONMENT__', '<set-via-env>')
$sensitiveConfigKeys = @(
    'ApiKey',
    'ApiSecret',
    'AppId',
    'AppSecret',
    'ClientId',
    'ClientSecret',
    'ConnectionString',
    'HashSecret',
    'InstrumentationKey',
    'Password',
    'Secret',
    'SecretKey',
    'SmtpPassword',
    'SmtpUsername',
    'TmnCode'
)

function Test-IsAllowedConfigValue {
    param([object]$Value)

    if ($null -eq $Value) {
        return $true
    }

    if ($Value -isnot [string]) {
        return $false
    }

    $trimmed = $Value.Trim()
    return $allowedEmptyValues -contains $trimmed
}

function Scan-ConfigObject {
    param(
        [object]$Node,
        [string]$Path,
        [string]$File
    )

    if ($null -eq $Node) {
        return
    }

    if ($Node -is [System.Management.Automation.PSCustomObject]) {
        foreach ($property in $Node.PSObject.Properties) {
            $childPath = if ($Path) { "$Path`:$($property.Name)" } else { $property.Name }
            Scan-ConfigObject -Node $property.Value -Path $childPath -File $File
        }
        return
    }

    $leafName = ($Path -split ':')[-1]
    if ($sensitiveConfigKeys -contains $leafName -and -not (Test-IsAllowedConfigValue -Value $Node)) {
        $relative = Resolve-Path -LiteralPath $File -Relative
        $findings.Add("$relative contains non-empty sensitive config '$Path'.")
    }
}

$configFiles = Get-ChildItem -LiteralPath $Root -Recurse -File |
    Where-Object {
        $_.FullName -notmatch $ignoredPathPattern -and
        $_.Name -like 'appsettings*.json'
    }

foreach ($file in $configFiles) {
    try {
        $json = Get-Content -LiteralPath $file.FullName -Raw | ConvertFrom-Json
        Scan-ConfigObject -Node $json -Path '' -File $file.FullName
    }
    catch {
        $findings.Add("$($file.FullName) could not be parsed as JSON: $($_.Exception.Message)")
    }
}

$secretPatterns = @(
    @{ Name = 'OpenAI/OpenRouter-style API key'; Pattern = 'sk-(?:or-v1-)?[A-Za-z0-9_-]{20,}' },
    @{ Name = 'Google OAuth client secret'; Pattern = 'GOCSPX-[A-Za-z0-9_-]+' },
    @{ Name = 'Google API key'; Pattern = 'AIza[0-9A-Za-z_-]{35}' },
    @{ Name = 'AWS access key'; Pattern = 'AKIA[0-9A-Z]{16}' },
    @{ Name = 'Database password in connection string'; Pattern = '(?i)\bpwd\s*=\s*[^;''"\s]+' },
    @{ Name = 'Application Insights instrumentation key'; Pattern = 'InstrumentationKey=[0-9a-fA-F-]{36}' },
    @{ Name = 'Private key block'; Pattern = '-----BEGIN [A-Z ]*PRIVATE KEY-----' }
)

$textExtensions = @(
    '.cs',
    '.cshtml',
    '.json',
    '.config',
    '.xml',
    '.yml',
    '.yaml',
    '.props',
    '.targets',
    '.ps1',
    '.js',
    '.css',
    '.md'
)

$textFiles = Get-ChildItem -LiteralPath $Root -Recurse -File |
    Where-Object {
        $_.FullName -notmatch $ignoredPathPattern -and
        $textExtensions -contains $_.Extension.ToLowerInvariant()
    }

foreach ($file in $textFiles) {
    $content = Get-Content -LiteralPath $file.FullName -Raw
    foreach ($entry in $secretPatterns) {
        if ($content -match $entry.Pattern) {
            $relative = Resolve-Path -LiteralPath $file.FullName -Relative
            $findings.Add("$relative matches $($entry.Name).")
        }
    }
}

if ($findings.Count -gt 0) {
    Write-Host "Secret scan failed:"
    $findings | Sort-Object -Unique | ForEach-Object { Write-Host " - $_" }
    exit 1
}

Write-Host "Secret scan passed."
