[CmdletBinding()]
param(
    [switch]$SkipBuild
)

$repositoryRoot = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$outputDirectory = Join-Path $repositoryRoot "artifacts\visual-studio-2026"

if (-not $SkipBuild) {
    & (Join-Path $PSScriptRoot "Build-VisualStudio2026Template.ps1") | Out-Host
}

$package = Get-ChildItem -LiteralPath $outputDirectory -Filter "ApiTemplate.VisualStudio2026.*.nupkg" -ErrorAction SilentlyContinue |
    Sort-Object LastWriteTimeUtc -Descending |
    Select-Object -First 1

if ($null -eq $package) {
    throw "Nenhum pacote foi encontrado. Execute Build-VisualStudio2026Template.ps1 primeiro."
}

# Remove a versão anterior para evitar entradas duplicadas no catálogo quando o
# mesmo PackageVersion é reconstruído durante o desenvolvimento do template.
dotnet new uninstall ApiTemplate.VisualStudio2026 2>&1 | Out-Null

dotnet new install $package.FullName
if ($LASTEXITCODE -ne 0) {
    throw "Não foi possível instalar o template."
}

Write-Host "Template instalado para o usuário atual." -ForegroundColor Green
Write-Host "Feche e abra novamente o Visual Studio 2026, procure por 'Clean ASP.NET Core API' e crie a solução." -ForegroundColor Yellow
Write-Host "A API gerada não contém .git nem remote configurado."
