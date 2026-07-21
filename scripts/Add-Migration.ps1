[CmdletBinding()]
param(
    [Parameter(Mandatory)]
    [ValidateNotNullOrEmpty()]
    [string]$Name
)

if ([string]::IsNullOrWhiteSpace($env:ConnectionStrings__DefaultConnection)) {
    throw "Defina ConnectionStrings__DefaultConnection no ambiente antes de gerar a migration."
}

dotnet ef migrations add $Name `
    --project ApiTemplate.Infrastructure `
    --startup-project ApiTemplate.Api `
    --context AppDbContext

if ($LASTEXITCODE -ne 0) {
    throw "Falha ao gerar a migration '$Name'."
}
