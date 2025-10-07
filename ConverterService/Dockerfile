# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081



# This stage is used to installing dependencies
FROM base AS installing_dependencies
RUN apt-get update && apt-get install -y libstdc++6 && apt-get install -y  glibc && apt-get install -y ffmpeg && apt-get install -y  gcc-aarch64-linux-gnu && apt-get install -y g++-aarch64-linux-gnu
RUN apt-get install -y gcc-arm-linux-gnueabihf && apt-get install -y g++-arm-linux-gnueabihf


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["ConverterService.csproj", "ConverterService/"]
RUN dotnet restore "./ConverterService/ConverterService.csproj"
COPY . .
WORKDIR "/src/ConverterService"
RUN dotnet build "./ConverterService.csproj" -c $BUILD_CONFIGURATION -o /app/build



# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
WORKDIR "/src/ConverterService"
RUN dotnet publish "./ConverterService.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false


# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ConverterService.dll"]