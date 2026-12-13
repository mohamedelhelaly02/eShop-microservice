FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
ARG BUILD_CONFIGURATION

COPY ["Directory.Packages.props", "./"]
COPY ["Services/Basket/Basket.Api/Basket.Api.csproj", "Services/Basket/Basket.Api/"]
COPY ["Services/Basket/Basket.Application/Basket.Application.csproj", "Services/Basket/Basket.Application/"]
COPY ["Services/Basket/Basket.Core/Basket.Core.csproj", "Services/Basket/Basket.Core/"]
COPY ["Services/Basket/Basket.Infrastructure/Basket.Infrastructure.csproj", "Services/Basket/Basket.Infrastructure/"]
RUN dotnet restore "Services/Basket/Basket.Api/Basket.Api.csproj"

COPY Services/Basket/Basket.Api/ Services/Basket/Basket.Api/
COPY Services/Basket/Basket.Application/ Services/Basket/Basket.Application/
COPY Services/Basket/Basket.Core/ Services/Basket/Basket.Core/
COPY Services/Basket/Basket.Infrastructure/ Services/Basket/Basket.Infrastructure/
COPY Services/Discount/Discount.Application/Protos/discount.proto Services/Discount/Discount.Application/Protos/discount.proto
RUN dotnet publish "Services/Basket/Basket.Api/Basket.Api.csproj" --configuration ${BUILD_CONFIGURATION} --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8001

ENTRYPOINT ["dotnet", "Basket.Api.dll"]