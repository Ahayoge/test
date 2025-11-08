FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ./Directory.Build.props ./
COPY ./Directory.Packages.props ./
COPY ["src/Infrastructure/Migrations/InpadStoreServer.Context.Migrations.PgSql/InpadStoreServer.Context.Migrations.PgSql.csproj", "src/Infrastructure/Migrations/InpadStoreServer.Context.Migrations.PgSql/"]
COPY ["src/Services/InpadStoreServer.Services.RabbitMq/InpadStoreServer.Services.RabbitMq.csproj", "src/Services/InpadStoreServer.Services.RabbitMq/"]
COPY ["src/Services/InpadStoreServer.Services.Cache/InpadStoreServer.Services.Cache.csproj", "src/Services/InpadStoreServer.Services.Cache/"]
COPY ["src/Services/InpadStoreServer.Services.EmailSender/InpadStoreServer.Services.EmailSender.csproj", "src/Services/InpadStoreServer.Services.EmailSender/"]
COPY ["src/Infrastructure/InpadStoreServer.Context/InpadStoreServer.Context.csproj", "src/Infrastructure/InpadStoreServer.Context/"]
COPY ["src/Services/InpadStoreServer.Services.FileStorage/InpadStoreServer.Services.FileStorage.csproj", "src/Services/InpadStoreServer.Services.FileStorage/"]
COPY ["src/Services/InpadStoreServer.Services.Logger/InpadStoreServer.Services.Logger.csproj", "src/Services/InpadStoreServer.Services.Logger/"]
COPY ["src/Application/InpadStoreServer.Application/InpadStoreServer.Application.csproj", "src/Application/InpadStoreServer.Application/"]
COPY ["src/Domain/InpadStoreServer.Domain/InpadStoreServer.Domain.csproj", "src/Domain/InpadStoreServer.Domain/"]
COPY ["src/Domain/InpadStoreServer.Infrastructure.Abstraction/InpadStoreServer.Infrastructure.Abstraction.csproj", "src/Domain/InpadStoreServer.Infrastructure.Abstraction/"]
COPY ["src/Shared/InpadStoreServer.Common/InpadStoreServer.Common.csproj", "src/Shared/InpadStoreServer.Common/"]
COPY ["src/Services/InpadStoreServer.Services.Settings/InpadStoreServer.Services.Settings.csproj", "src/Services/InpadStoreServer.Services.Settings/"]
COPY ["src/Presentation/Api/InpadStoreServer.Api/InpadStoreServer.Api.csproj", "src/Presentation/Api/InpadStoreServer.Api/"]
COPY ["src/Application/InpadStoreServer.UseCases/InpadStoreServer.UseCases.csproj", "src/Application/InpadStoreServer.UseCases/"]

RUN dotnet restore "src/Presentation/Api/InpadStoreServer.Api/InpadStoreServer.Api.csproj"
COPY . .
WORKDIR "/src/src/Presentation/Api/InpadStoreServer.Api"
RUN dotnet build "InpadStoreServer.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "InpadStoreServer.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY src/Presentation/Api/InpadStoreServer.Api/Resources/ /app/Resources/
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "InpadStoreServer.Api.dll"]