
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy the complete monorepo
COPY . .

# Restore the complete solution
RUN dotnet restore AgentFramework.slnx

# Publish only the API application
RUN dotnet publish AgentFramework.Api/AgentFramework.Api.csproj \
    -c Release \
    --no-restore \
    -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "AgentFramework.Api.dll"]
