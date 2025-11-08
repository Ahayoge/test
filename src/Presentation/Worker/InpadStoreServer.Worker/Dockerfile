FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ./Directory.Build.props ./
COPY ./Directory.Packages.props ./
COPY ["src/Presentation/Worker/InpadStoreServer.Worker/InpadStoreServer.Worker.csproj", "src/Presentation/Worker/InpadStoreServer.Worker/"]
COPY ["src/Domain/InpadStoreServer.Infrastructure.Abstraction/InpadStoreServer.Infrastructure.Abstraction.csproj", "src/Domain/InpadStoreServer.Infrastructure.Abstraction/"]
COPY ["src/Domain/InpadStoreServer.Domain/InpadStoreServer.Domain.csproj", "src/Domain/InpadStoreServer.Domain/"]
COPY ["src/Shared/InpadStoreServer.Common/InpadStoreServer.Common.csproj", "src/Shared/InpadStoreServer.Common/"]
COPY ["src/Services/InpadStoreServer.Services.RabbitMq/InpadStoreServer.Services.RabbitMq.csproj", "src/Services/InpadStoreServer.Services.RabbitMq/"]
COPY ["src/Services/InpadStoreServer.Services.Settings/InpadStoreServer.Services.Settings.csproj", "src/Services/InpadStoreServer.Services.Settings/"]
COPY ["src/Services/InpadStoreServer.Services.EmailSender/InpadStoreServer.Services.EmailSender.csproj", "src/Services/InpadStoreServer.Services.EmailSender/"]
COPY ["src/Services/InpadStoreServer.Services.Logger/InpadStoreServer.Services.Logger.csproj", "src/Services/InpadStoreServer.Services.Logger/"]
RUN dotnet restore "src/Presentation/Worker/InpadStoreServer.Worker/InpadStoreServer.Worker.csproj"
COPY . .
WORKDIR "/src/src/Presentation/Worker/InpadStoreServer.Worker"
RUN dotnet build "InpadStoreServer.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "InpadStoreServer.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "InpadStoreServer.Worker.dll"]
