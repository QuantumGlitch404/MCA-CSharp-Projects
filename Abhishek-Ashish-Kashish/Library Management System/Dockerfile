
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY . .
RUN dotnet restore LibraryManagementSystem.csproj
RUN dotnet publish LibraryManagementSystem.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

RUN mkdir -p /app/data

COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
ENV DatabaseProvider=Sqlite
ENV ConnectionStrings__DefaultConnection="Data Source=/app/data/library.db"

EXPOSE 10000

CMD ["sh", "-c", "dotnet LibraryManagementSystem.dll --initialize-database && dotnet LibraryManagementSystem.dll --urls \"http://0.0.0.0:${PORT:-10000}\""]
