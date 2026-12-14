FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY test.csproj ./
RUN dotnet restore
COPY Program.cs ./
RUN dotnet publish -c Release --no-restore -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled
WORKDIR /app
COPY --from=build /app/publish ./
COPY wwwroot ./wwwroot
ENV PORT=8080 DOTNET_EnableDiagnostics=0
ENTRYPOINT ["dotnet", "test.dll"]
