FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# copy csproj and restore as distinct layers
COPY site/*.sln .
COPY site/*.csproj ./site/
RUN dotnet restore site/site.csproj

# copy everything else and build app
COPY site/. ./site/
WORKDIR /src/site
RUN dotnet publish -c release -o /app --no-restore

# final stage/image
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app ./
ENTRYPOINT ["dotnet", "site.dll"]
