FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/ApiGateway/Wonga.Gateway/Wonga.Gateway.csproj", "src/ApiGateway/Wonga.Gateway/"]
RUN dotnet restore "src/ApiGateway/Wonga.Gateway/Wonga.Gateway.csproj"
COPY . .
WORKDIR "/src/src/ApiGateway/Wonga.Gateway"
RUN dotnet build "Wonga.Gateway.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Wonga.Gateway.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Wonga.Gateway.dll"]
