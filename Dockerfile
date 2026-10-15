# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore
RUN dotnet publish src/VoiceDiagnostic.Api/VoiceDiagnostic.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://0.0.0.0:5090
EXPOSE 5090
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "VoiceDiagnostic.Api.dll"]
