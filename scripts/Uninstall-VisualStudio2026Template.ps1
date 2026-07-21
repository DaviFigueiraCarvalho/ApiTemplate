[CmdletBinding()]
param()

dotnet new uninstall ApiTemplate.VisualStudio2026
if ($LASTEXITCODE -ne 0) {
    throw "Não foi possível desinstalar o template."
}

Write-Host "Template removido do usuário atual. Reinicie o Visual Studio 2026." -ForegroundColor Green
