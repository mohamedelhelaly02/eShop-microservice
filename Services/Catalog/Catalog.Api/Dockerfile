FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
ARG BUILD_CONFIGURATION

COPY ["Directory.Packages.props", "./"]
COPY ["Services/Catalog/Catalog.Api/Catalog.Api.csproj", "Services/Catalog/Catalog.Api/"]
COPY ["Services/Catalog/Catalog.Application/Catalog.Application.csproj", "Services/Catalog/Catalog.Application/"]
COPY ["Services/Catalog/Catalog.Core/Catalog.Core.csproj", "Services/Catalog/Catalog.Core/"]
COPY ["Services/Catalog/Catalog.Infrastructure/Catalog.Infrastructure.csproj", "Services/Catalog/Catalog.Infrastructure/"]
COPY ["Infrastructure/Common.Logging/Common.Logging.csproj", "Infrastructure/Common.Logging/"]

RUN dotnet restore "Services/Catalog/Catalog.Api/Catalog.Api.csproj"

COPY Services/Catalog/Catalog.Api/ Services/Catalog/Catalog.Api/
COPY Services/Catalog/Catalog.Application/ Services/Catalog/Catalog.Application/
COPY Services/Catalog/Catalog.Core/ Services/Catalog/Catalog.Core/
COPY Services/Catalog/Catalog.Infrastructure/ Services/Catalog/Catalog.Infrastructure/
COPY Infrastructure/Common.Logging/ Infrastructure/Common.Logging/

RUN dotnet publish "Services/Catalog/Catalog.Api/Catalog.Api.csproj" --configuration ${BUILD_CONFIGURATION} --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8000

ENTRYPOINT ["dotnet", "Catalog.Api.dll"]