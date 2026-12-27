# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy solution and project files for layer caching
COPY EntityFrameworkLearn.sln ./
COPY Api/Api.csproj Api/
COPY Application/Application.csproj Application/
COPY Data/Data.csproj Data/
COPY Domain/Domain.csproj Domain/

RUN dotnet restore Api/Api.csproj

# Copy the rest of the source code and publish
COPY . .
WORKDIR /src/Api
RUN dotnet publish Api.csproj -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

# Run as non-root user for security
USER $APP_UID
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Api.dll"]
