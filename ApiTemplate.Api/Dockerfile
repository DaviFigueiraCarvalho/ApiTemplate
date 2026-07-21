FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Directory.Build.props", "."]
COPY ["Directory.Packages.props", "."]
COPY ["ApiTemplate.Api/ApiTemplate.Api.csproj", "ApiTemplate.Api/"]
COPY ["ApiTemplate.Application/ApiTemplate.Application.csproj", "ApiTemplate.Application/"]
COPY ["ApiTemplate.Domain/ApiTemplate.Domain.csproj", "ApiTemplate.Domain/"]
COPY ["ApiTemplate.Infrastructure/ApiTemplate.Infrastructure.csproj", "ApiTemplate.Infrastructure/"]
RUN dotnet restore "ApiTemplate.Api/ApiTemplate.Api.csproj"
COPY . .
WORKDIR "/src/ApiTemplate.Api"
RUN dotnet publish "ApiTemplate.Api.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ApiTemplate.Api.dll"]
