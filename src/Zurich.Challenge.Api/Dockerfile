# =========================
# Base image para runtime
# =========================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Development
EXPOSE 8080

# =========================
# Build stage
# =========================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copiar todos os csproj para cache de restore mantendo estrutura de pastas
COPY ["src/Zurich.Challenge.Domain/Zurich.Challenge.Domain.csproj", "Zurich.Challenge.Domain/"]
COPY ["src/Zurich.Challenge.Application/Zurich.Challenge.Application.csproj", "Zurich.Challenge.Application/"]
COPY ["src/Zurich.Challenge.Infrastructure/Zurich.Challenge.Infrastructure.csproj", "Zurich.Challenge.Infrastructure/"]
COPY ["src/Zurich.Challenge.Api/Zurich.Challenge.Api.csproj", "Zurich.Challenge.Api/"]

# Restaurar todos os projetos a partir da raiz
RUN dotnet restore "Zurich.Challenge.Api/Zurich.Challenge.Api.csproj"

# Copiar todo o código mantendo a estrutura
COPY . .

# Publish a partir do projeto da API
RUN dotnet publish "src/Zurich.Challenge.Api/Zurich.Challenge.Api.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    /p:UseAppHost=false

# =========================
# Final stage
# =========================
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Zurich.Challenge.Api.dll"]