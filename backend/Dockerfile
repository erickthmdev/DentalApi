FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copia apenas os arquivos de projeto para restaurar dependências em camada de cache
COPY DentalApi.sln .
COPY src/DentalApi.Domain/DentalApi.Domain.csproj src/DentalApi.Domain/
COPY src/DentalApi.Application/DentalApi.Application.csproj src/DentalApi.Application/
COPY src/DentalApi.Infrastructure/DentalApi.Infrastructure.csproj src/DentalApi.Infrastructure/
COPY src/DentalApi.API/DentalApi.API.csproj src/DentalApi.API/
COPY tests/DentalApi.UnitTests/DentalApi.UnitTests.csproj tests/DentalApi.UnitTests/
COPY tests/DentalApi.IntegrationTests/DentalApi.IntegrationTests.csproj tests/DentalApi.IntegrationTests/

RUN dotnet restore

# Copia o restante do código e publica a API
COPY . .
RUN dotnet publish src/DentalApi.API/DentalApi.API.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .

USER app

ENTRYPOINT ["dotnet", "DentalApi.API.dll"]
