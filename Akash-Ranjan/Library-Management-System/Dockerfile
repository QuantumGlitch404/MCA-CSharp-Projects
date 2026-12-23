# Stage 1: Restore & Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files first for better layer caching
COPY ["LibraryManagementSystem.sln", "./"]
COPY ["src/LibrarySystem.Domain/LibrarySystem.Domain.csproj", "src/LibrarySystem.Domain/"]
COPY ["src/LibrarySystem.Application/LibrarySystem.Application.csproj", "src/LibrarySystem.Application/"]
COPY ["src/LibrarySystem.Infrastructure/LibrarySystem.Infrastructure.csproj", "src/LibrarySystem.Infrastructure/"]
COPY ["src/LibrarySystem.Web/LibrarySystem.Web.csproj", "src/LibrarySystem.Web/"]
COPY ["tests/LibrarySystem.Tests/LibrarySystem.Tests.csproj", "tests/LibrarySystem.Tests/"]

RUN dotnet restore "src/LibrarySystem.Web/LibrarySystem.Web.csproj"

# Copy remaining source and publish
COPY . .
WORKDIR "/src/src/LibrarySystem.Web"
RUN dotnet publish "LibrarySystem.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

RUN mkdir -p /app/data /app/logs && adduser --disabled-password --gecos "" appuser && chown -R appuser:appuser /app
USER appuser

COPY --from=build /app/publish .
EXPOSE 8080

ENTRYPOINT ["dotnet", "LibrarySystem.Web.dll"]
