# ApiTemplate

API ASP.NET Core em arquitetura por camadas, pronta para receber regras de negócio.
A solução inclui autenticação JWT, PostgreSQL, EF Core, Docker e testes de integração.

## Pré-requisitos

- .NET 10 SDK;
- PostgreSQL 16 ou Docker Desktop;
- uma chave JWT aleatória com pelo menos 32 caracteres.

## Executar com Docker

Crie o arquivo local de ambiente e substitua todos os valores indicados:

```powershell
Copy-Item .env.example .env
docker compose up --build
```

A API ficará disponível em `http://localhost:8080` e o PostgreSQL em
`localhost:5432`.

## Executar sem Docker

Configure os secrets no projeto da API:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=api_template;Username=api_user;Password=SUA_SENHA" --project ApiTemplate.Api
dotnet user-secrets set "Jwt:Key" "SUA_CHAVE_ALEATORIA_COM_PELO_MENOS_32_CARACTERES" --project ApiTemplate.Api
dotnet user-secrets set "BootstrapAdmin:Enabled" "true" --project ApiTemplate.Api
dotnet user-secrets set "BootstrapAdmin:Username" "admin" --project ApiTemplate.Api
dotnet user-secrets set "BootstrapAdmin:Password" "SUA_SENHA_FORTE" --project ApiTemplate.Api
dotnet run --project ApiTemplate.Api
```

Após o primeiro acesso, desative `BootstrapAdmin:Enabled`. O bootstrap só cria o
administrador quando o username ainda não existe.

## Endpoints iniciais

| Método | Rota | Acesso |
| --- | --- | --- |
| `GET` | `/health` | público |
| `POST` | `/api/v1/auth/login` | público, com rate limit |
| `GET` | `/api/v1/auth/me` | autenticado |
| `GET` | `/api/v1/users` | administrador |
| `GET` | `/api/v1/users/{id}` | administrador |
| `POST` | `/api/v1/users` | administrador |

Envie o token nas requisições autenticadas como
`Authorization: Bearer <accessToken>`.

## Migrations

Com `ConnectionStrings__DefaultConnection` definido no ambiente:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\Add-Migration.ps1 -Name NomeDaMigration
dotnet ef database update --project ApiTemplate.Infrastructure --startup-project ApiTemplate.Api
```

`Database:ApplyMigrationsOnStartup` fica desativado por padrão e ativado no ambiente
de desenvolvimento. Em produção, aplique as migrations durante ou antes do deploy.

## Onde adicionar regras de negócio

1. Entidades e regras puras em `ApiTemplate.Domain`.
2. Contratos, casos de uso e DTOs em `ApiTemplate.Application`.
3. Persistência e integrações em `ApiTemplate.Infrastructure`.
4. Controllers e configuração HTTP em `ApiTemplate.Api`.
5. Testes dos fluxos em `ApiTemplate.Tests.Integration`.

As versões dos pacotes NuGet estão centralizadas em `Directory.Packages.props`.

## Git

A solução é criada sem repositório e sem remote. Quando estiver na pasta correta:

```powershell
git init -b main
git remote add origin https://github.com/sua-organizacao/seu-repositorio.git
git remote -v
```

Nunca envie `.env`, secrets, dumps ou backups ao Git; eles já estão cobertos pelo
`.gitignore`.

## Validação

```powershell
dotnet restore ApiTemplate.slnx
dotnet build ApiTemplate.slnx --no-restore
dotnet test ApiTemplate.slnx --no-build
```
