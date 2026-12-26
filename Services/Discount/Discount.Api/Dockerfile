FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
ARG BUILD_CONFIGURATION

COPY ["Directory.Packages.props", "./"]
COPY ["Services/Discount/Discount.Api/Discount.Api.csproj", "Services/Discount/Discount.Api/"]
COPY ["Services/Discount/Discount.Application/Discount.Application.csproj", "Services/Discount/Discount.Application/"]
COPY ["Services/Discount/Discount.Core/Discount.Core.csproj", "Services/Discount/Discount.Core/"]
COPY ["Services/Discount/Discount.Infrastructure/Discount.Infrastructure.csproj", "Services/Discount/Discount.Infrastructure/"]
RUN dotnet restore "Services/Discount/Discount.Api/Discount.Api.csproj"

COPY Services/Discount/Discount.Api/ Services/Discount/Discount.Api/
COPY Services/Discount/Discount.Application/ Services/Discount/Discount.Application/
COPY Services/Discount/Discount.Core/ Services/Discount/Discount.Core/
COPY Services/Discount/Discount.Infrastructure/ Services/Discount/Discount.Infrastructure/
RUN dotnet publish "Services/Discount/Discount.Api/Discount.Api.csproj" --configuration ${BUILD_CONFIGURATION} --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Install debugging prerequisites and vsdbg
RUN apt-get update && apt-get install -y curl unzip && rm -rf /var/lib/apt/lists/*

RUN curl -sSL https://aka.ms/getvsdbgsh | sh /dev/stdin -v latest -l /vsdbg

COPY --from=build /app/publish .

EXPOSE 8002

ENTRYPOINT ["dotnet", "Discount.Api.dll"]