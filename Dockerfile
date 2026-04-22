# Official .NET images are Linux. Use Linux containers in Docker Desktop:
# System tray Docker icon -> "Switch to Linux containers..."
# Or build with: docker build --platform linux/amd64 -t sampleapi .

FROM --platform=linux/amd64 mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY SampleApi.csproj .
RUN dotnet restore
COPY . .
RUN dotnet publish SampleApi.csproj -c Release -o /app/publish --no-restore

FROM --platform=linux/amd64 mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "SampleApi.dll"]