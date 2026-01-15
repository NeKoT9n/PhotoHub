FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["PhotoService.Api/PhotoService.Api.csproj", "PhotoService.Api/"]
COPY ["PhotoService.Application/PhotoService.Application.csproj", "PhotoService.Application/"]
COPY ["PhotoService.Domain/PhotoService.Domain.csproj", "PhotoService.Domain/"]
COPY ["PhotoService.Infrastructure/PhotoService.Infrastructure.csproj", "PhotoService.Infrastructure/"]

RUN dotnet restore "PhotoService.Api/PhotoService.Api.csproj"

COPY . .

WORKDIR "/src/PhotoService.Api"
RUN dotnet build "PhotoService.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "PhotoService.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PhotoService.Api.dll"]