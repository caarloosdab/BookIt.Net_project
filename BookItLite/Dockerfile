FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:10000
EXPOSE 10000

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY BookItLite.csproj ./
RUN dotnet restore BookItLite.csproj
COPY . ./
RUN dotnet publish BookItLite.csproj --configuration Release --output /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish ./
ENTRYPOINT ["dotnet", "BookItLite.dll"]
