
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
ARG BUILD_CONFIGURATION=Debug

COPY ["Directory.Packages.props", "./"]
COPY ["Services/Ordering/Ordering.Api/Ordering.Api.csproj", "Services/Ordering/Ordering.Api/"]
COPY ["Services/Ordering/Ordering.Application/Ordering.Application.csproj", "Services/Ordering/Ordering.Application/"]
COPY ["Services/Ordering/Ordering.Core/Ordering.Core.csproj", "Services/Ordering/Ordering.Core/"]
COPY ["Services/Ordering/Ordering.Infrastructure/Ordering.Infrastructure.csproj", "Services/Ordering/Ordering.Infrastructure/"]
COPY ["Infrastructure/EventBus.Messages/EventBus.Messages.csproj", "Infrastructure/EventBus.Messages/"]
RUN dotnet restore "Services/Ordering/Ordering.Api/Ordering.Api.csproj"

COPY Services/Ordering/Ordering.Api/ Services/Ordering/Ordering.Api/
COPY Services/Ordering/Ordering.Application/ Services/Ordering/Ordering.Application/
COPY Services/Ordering/Ordering.Core/ Services/Ordering/Ordering.Core/
COPY Services/Ordering/Ordering.Infrastructure/ Services/Ordering/Ordering.Infrastructure/
COPY Infrastructure/EventBus.Messages/ Infrastructure/EventBus.Messages/

RUN dotnet publish "Services/Ordering/Ordering.Api/Ordering.Api.csproj" \
    --configuration ${BUILD_CONFIGURATION} \
    --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Install debugging prerequisites and vsdbg
RUN apt-get update && apt-get install -y curl unzip && rm -rf /var/lib/apt/lists/*

RUN curl -sSL https://aka.ms/getvsdbgsh | sh /dev/stdin -v latest -l /vsdbg

COPY --from=build /app/publish .

EXPOSE 8003

ENTRYPOINT ["dotnet", "Ordering.Api.dll"]