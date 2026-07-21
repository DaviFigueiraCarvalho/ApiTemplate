[CmdletBinding()]
param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release"
)

$repositoryRoot = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$packageProject = Join-Path $repositoryRoot "packaging\VisualStudio2026\ApiTemplate.VisualStudio2026.TemplatePack.csproj"
$outputDirectory = Join-Path $repositoryRoot "artifacts\visual-studio-2026"

New-Item -ItemType Directory -Path $outputDirectory -Force | Out-Null

dotnet pack $packageProject `
    --configuration $Configuration `
    --output $outputDirectory `
    --nologo

if ($LASTEXITCODE -ne 0) {
    throw "Não foi possível empacotar o template do Visual Studio 2026."
}

$package = Get-ChildItem -LiteralPath $outputDirectory -Filter "ApiTemplate.VisualStudio2026.*.nupkg" |
    Sort-Object LastWriteTimeUtc -Descending |
    Select-Object -First 1

if ($null -eq $package) {
    throw "O pacote do template não foi encontrado em: $outputDirectory"
}

Write-Host "Template criado em: $($package.FullName)" -ForegroundColor Green
Write-Output $package.FullName
