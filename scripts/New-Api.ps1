[CmdletBinding()]
param(
    [Parameter(Mandatory)]
    [ValidateNotNullOrEmpty()]
    [string]$Name,

    [string]$Output,

    [switch]$InitializeGit
)

$sourceRoot = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path

if ([string]::IsNullOrWhiteSpace($Output)) {
    $Output = Join-Path (Split-Path $sourceRoot -Parent) $Name
}

$targetPath = [System.IO.Path]::GetFullPath($Output)

if ($targetPath -eq $sourceRoot) {
    throw "A saída deve ser diferente da pasta do template."
}

if (Test-Path $targetPath) {
    $existingItems = @(Get-ChildItem -LiteralPath $targetPath -Force)
    if ($existingItems.Count -gt 0) {
        throw "A pasta de saída já existe e não está vazia: $targetPath"
    }
}

dotnet new install $sourceRoot --force
if ($LASTEXITCODE -ne 0) {
    throw "Não foi possível instalar ou atualizar o template local."
}

dotnet new clean-api --name $Name --output $targetPath
if ($LASTEXITCODE -ne 0) {
    throw "Não foi possível gerar a nova API."
}

if ($InitializeGit) {
    git -C $targetPath init -b main
    if ($LASTEXITCODE -ne 0) {
        throw "A API foi criada, mas o repositório Git não pôde ser inicializado."
    }
}

Write-Host "API criada em: $targetPath" -ForegroundColor Green
Write-Host "Nenhum remote Git foi configurado." -ForegroundColor Yellow
Write-Host "Confira com: git -C `"$targetPath`" remote -v"
