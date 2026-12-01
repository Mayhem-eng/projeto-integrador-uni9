# ---- build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY Pizzaria.csproj ./
RUN dotnet restore Pizzaria.csproj
COPY . .
RUN dotnet publish Pizzaria.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

# ---- execução
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "Pizzaria.dll"]
