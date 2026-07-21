# Clean API Template

Template reutilizável de API ASP.NET Core com arquitetura em camadas, autenticação JWT,
PostgreSQL, EF Core, Docker e testes de integração.

O projeto contém somente infraestrutura transversal. Não há entidades, endpoints,
migrations ou serviços ligados a uma regra de negócio específica.

## O que já vem pronto

- projetos `Api`, `Application`, `Domain`, `Infrastructure` e `Tests.Integration`;
- autenticação por usuário e senha com BCrypt;
- emissão e validação de JWT com issuer, audience e expiração;
- autorização hierárquica por `User`, `Manager` e `Administrator`;
- cadastro e consulta administrativa de usuários;
- EF Core com PostgreSQL e migration inicial;
- suporte a `ConnectionStrings:DefaultConnection` e `DATABASE_URL`;
- CORS configurável, rate limiting, headers de segurança e Problem Details;
- health check em `GET /health`;
- Swagger em ambiente `Development`;
- Docker Compose para desenvolvimento local;
- testes de integração com banco em memória;
- workflow genérico de build, testes e imagem Docker;
- template moderno para `dotnet new` e para a janela **Criar um novo projeto** do
  Visual Studio 2026.

## Instalar no Visual Studio 2026

Feche o Visual Studio e execute, no PowerShell, a partir deste repositório:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\Install-VisualStudio2026Template.ps1
```

O script gera o pacote em `artifacts\visual-studio-2026`, instala-o apenas para o
usuário atual e não altera o Git deste repositório. Abra novamente o Visual Studio
2026, selecione **Criar um novo projeto** e procure por:

```text
Clean ASP.NET Core API
```

Informe o nome e a pasta da nova API. O Visual Studio criará a solução `.slnx`
completa, com os cinco projetos e todos os arquivos compartilhados da raiz. O texto
`ApiTemplate` será substituído pelo nome informado.

Para gerar somente o pacote, sem instalá-lo:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\Build-VisualStudio2026Template.ps1
```

Para remover o template do usuário atual:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\Uninstall-VisualStudio2026Template.ps1
```

Depois de instalar, remover ou atualizar o pacote, reinicie o Visual Studio para que
o catálogo de templates seja recarregado.

## Criar uma API nova sem herdar este repositório

Esta é a forma recomendada. O gerador exclui `.git`, `.vs`, `bin`, `obj`, arquivos de
ambiente e backups. A API nova nasce sem remoto Git configurado.

> Não copie a pasta inteira pelo Explorer: arquivos ocultos como `.git` podem ir junto
> e manter o remoto deste repositório. Use o gerador abaixo ou `git archive`.

No PowerShell, a partir deste repositório:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\New-Api.ps1 `
  -Name MinhaEmpresa.Catalogo `
  -Output ..\MinhaEmpresa.Catalogo `
  -InitializeGit
```

O nome `ApiTemplate` é substituído no nome da solução, projetos, pastas, namespaces,
Docker e configurações. O `git init` é opcional e não adiciona nenhum remoto.

Depois, já na nova pasta:

```powershell
git remote -v
git remote add origin https://github.com/sua-organizacao/seu-repositorio.git
```

O primeiro comando deve retornar vazio. Adicione o remoto somente depois de conferir
que está dentro da pasta nova.

Também é possível usar diretamente o mecanismo do .NET:

```powershell
dotnet new install . --force
dotnet new clean-api -n MinhaEmpresa.Catalogo -o ..\MinhaEmpresa.Catalogo
```

## Executar com Docker

Crie o arquivo local de ambiente e substitua todos os valores indicados:

```powershell
Copy-Item .env.example .env
docker compose up --build
```

A API ficará disponível em `http://localhost:8080` e o PostgreSQL em
`localhost:5432`.

Nunca envie `.env`, secrets, dumps ou backups para o Git. Eles já estão cobertos pelo
`.gitignore` e pelo template.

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

O login retorna o token sem o prefixo `Bearer`. Envie-o nas próximas requisições como:

```text
Authorization: Bearer <accessToken>
```

## Migrations

Com `ConnectionStrings__DefaultConnection` definido no ambiente:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\Add-Migration.ps1 -Name NomeDaMigration
dotnet ef database update --project ApiTemplate.Infrastructure --startup-project ApiTemplate.Api
```

`Database:ApplyMigrationsOnStartup` fica desativado por padrão e ativado no ambiente
de desenvolvimento. Em produção, escolha conscientemente entre aplicar migrations no
deploy ou antes dele.

## Onde começar uma regra de negócio

1. Crie entidades e regras puras em `ApiTemplate.Domain`.
2. Crie contratos, casos de uso e DTOs em `ApiTemplate.Application`.
3. Implemente persistência e integrações em `ApiTemplate.Infrastructure`.
4. Exponha a funcionalidade em `ApiTemplate.Api`.
5. Cubra o fluxo em `ApiTemplate.Tests.Integration`.

As versões dos NuGet packages estão centralizadas em `Directory.Packages.props`.
Adicionar um módulo novo não exige recriar os projetos internos nem reinstalar os
pacotes manualmente; `dotnet restore` resolve as dependências declaradas.

## Validação

```powershell
dotnet restore ApiTemplate.slnx
dotnet build ApiTemplate.slnx --no-restore
dotnet test ApiTemplate.slnx --no-build
```
