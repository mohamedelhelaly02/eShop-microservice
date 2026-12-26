FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
ARG BUILD_CONFIGURATION

COPY ["Directory.Packages.props", "./"]
COPY ["Services/Catalog/Catalog.Api/Catalog.Api.csproj", "Services/Catalog/Catalog.Api/"]
COPY ["Services/Catalog/Catalog.Application/Catalog.Application.csproj", "Services/Catalog/Catalog.Application/"]
COPY ["Services/Catalog/Catalog.Core/Catalog.Core.csproj", "Services/Catalog/Catalog.Core/"]
COPY ["Services/Catalog/Catalog.Infrastructure/Catalog.Infrastructure.csproj", "Services/Catalog/Catalog.Infrastructure/"]
RUN dotnet restore "Services/Catalog/Catalog.Api/Catalog.Api.csproj"

COPY Services/Catalog/Catalog.Api/ Services/Catalog/Catalog.Api/
COPY Services/Catalog/Catalog.Application/ Services/Catalog/Catalog.Application/
COPY Services/Catalog/Catalog.Core/ Services/Catalog/Catalog.Core/
COPY Services/Catalog/Catalog.Infrastructure/ Services/Catalog/Catalog.Infrastructure/
RUN dotnet publish "Services/Catalog/Catalog.Api/Catalog.Api.csproj" --configuration ${BUILD_CONFIGURATION} --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Install debugging prerequisites and vsdbg
RUN apt-get update && apt-get install -y curl unzip && rm -rf /var/lib/apt/lists/*

RUN curl -sSL https://aka.ms/getvsdbgsh | sh /dev/stdin -v latest -l /vsdbg

COPY --from=build /app/publish .

EXPOSE 8000

ENTRYPOINT ["dotnet", "Catalog.Api.dll"]