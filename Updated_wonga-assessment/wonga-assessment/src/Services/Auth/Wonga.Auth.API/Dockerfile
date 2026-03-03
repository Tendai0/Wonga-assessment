FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5001
RUN apt-get update && apt-get install -y --no-install-recommends curl && rm -rf /var/lib/apt/lists/*
RUN apt-get update && apt-get install -y --no-install-recommends curl && rm -rf /var/lib/apt/lists/*

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/Services/Auth/Wonga.Auth.API/Wonga.Auth.API.csproj", "src/Services/Auth/Wonga.Auth.API/"]
COPY ["src/Services/Auth/Wonga.Auth.Application/Wonga.Auth.Application.csproj", "src/Services/Auth/Wonga.Auth.Application/"]
COPY ["src/Services/Auth/Wonga.Auth.Domain/Wonga.Auth.Domain.csproj", "src/Services/Auth/Wonga.Auth.Domain/"]
COPY ["src/Services/Auth/Wonga.Auth.Infrastructure/Wonga.Auth.Infrastructure.csproj", "src/Services/Auth/Wonga.Auth.Infrastructure/"]

RUN dotnet restore "src/Services/Auth/Wonga.Auth.API/Wonga.Auth.API.csproj"

COPY . .
WORKDIR "/src/src/Services/Auth/Wonga.Auth.API"
RUN dotnet build "Wonga.Auth.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Wonga.Auth.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Wonga.Auth.API.dll"]
