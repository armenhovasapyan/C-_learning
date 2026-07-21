# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS base
WORKDIR /app
EXPOSE 8080

# Development
FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS dev-env
WORKDIR /src

RUN apt-get update && apt-get install -y curl wget unzip procps && rm -rf /var/lib/apt/lists/*

COPY *.csproj .
RUN dotnet restore

COPY . .

CMD ["dotnet", "watch", "run", "--urls", "http://0.0.0.0:8080"]

# Publish
FROM dev-env AS publish
RUN dotnet publish DotNetDocker.csproj -c Release -o /app/publish

# Runtime image
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DotNetDocker.dll"]