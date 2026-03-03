FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/Frontend/Wonga.Web/Wonga.Web.csproj", "src/Frontend/Wonga.Web/"]
RUN dotnet restore "src/Frontend/Wonga.Web/Wonga.Web.csproj"

COPY . .
WORKDIR "/src/src/Frontend/Wonga.Web"
RUN dotnet publish "Wonga.Web.csproj" -c Release -o /app/publish

FROM nginx:alpine AS final
WORKDIR /usr/share/nginx/html
RUN rm -rf ./*
COPY --from=build /app/publish/wwwroot .
COPY src/Frontend/Wonga.Web/nginx.conf /etc/nginx/nginx.conf
EXPOSE 80
