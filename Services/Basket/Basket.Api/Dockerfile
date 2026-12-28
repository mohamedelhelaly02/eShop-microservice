FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
ARG BUILD_CONFIGURATION

COPY ["Directory.Packages.props", "./"]
COPY ["Services/Basket/Basket.Api/Basket.Api.csproj", "Services/Basket/Basket.Api/"]
COPY ["Services/Basket/Basket.Application/Basket.Application.csproj", "Services/Basket/Basket.Application/"]
COPY ["Services/Basket/Basket.Core/Basket.Core.csproj", "Services/Basket/Basket.Core/"]
COPY ["Services/Basket/Basket.Infrastructure/Basket.Infrastructure.csproj", "Services/Basket/Basket.Infrastructure/"]
COPY ["Infrastructure/EventBus.Messages/EventBus.Messages.csproj", "Infrastructure/EventBus.Messages/"]
RUN dotnet restore "Services/Basket/Basket.Api/Basket.Api.csproj"

COPY Services/Basket/Basket.Api/ Services/Basket/Basket.Api/
COPY Services/Basket/Basket.Application/ Services/Basket/Basket.Application/
COPY Services/Basket/Basket.Core/ Services/Basket/Basket.Core/
COPY Services/Basket/Basket.Infrastructure/ Services/Basket/Basket.Infrastructure/
COPY Services/Discount/Discount.Application/Protos/discount.proto Services/Discount/Discount.Application/Protos/discount.proto
COPY Infrastructure/EventBus.Messages/ Infrastructure/EventBus.Messages/

RUN dotnet publish "Services/Basket/Basket.Api/Basket.Api.csproj" --configuration ${BUILD_CONFIGURATION} --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Install debugging prerequisites and vsdbg
RUN apt-get update && apt-get install -y curl unzip && rm -rf /var/lib/apt/lists/*

RUN curl -sSL https://aka.ms/getvsdbgsh | sh /dev/stdin -v latest -l /vsdbg

COPY --from=build /app/publish .

EXPOSE 8001

ENTRYPOINT ["dotnet", "Basket.Api.dll"]