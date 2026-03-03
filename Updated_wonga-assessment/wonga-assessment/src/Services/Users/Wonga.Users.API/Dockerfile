FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5002
RUN apt-get update && apt-get install -y --no-install-recommends curl && rm -rf /var/lib/apt/lists/*
RUN apt-get update && apt-get install -y --no-install-recommends curl && rm -rf /var/lib/apt/lists/*

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/Services/Users/Wonga.Users.API/Wonga.Users.API.csproj", "src/Services/Users/Wonga.Users.API/"]
COPY ["src/Services/Users/Wonga.Users.Application/Wonga.Users.Application.csproj", "src/Services/Users/Wonga.Users.Application/"]
COPY ["src/Services/Users/Wonga.Users.Domain/Wonga.Users.Domain.csproj", "src/Services/Users/Wonga.Users.Domain/"]
COPY ["src/Services/Users/Wonga.Users.Infrastructure/Wonga.Users.Infrastructure.csproj", "src/Services/Users/Wonga.Users.Infrastructure/"]

RUN dotnet restore "src/Services/Users/Wonga.Users.API/Wonga.Users.API.csproj"

COPY . .
WORKDIR "/src/src/Services/Users/Wonga.Users.API"
RUN dotnet build "Wonga.Users.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Wonga.Users.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Wonga.Users.API.dll"]
