# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/runtime:10.0 AS base
# Do not switch to a non-existent user here. Visual Studio may set APP_UID during fast-mode builds,
# but when building locally the variable may be unset which causes failures. Keep default user.
WORKDIR /app


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["MALIK_ABDULREHMAN_31_VP_PROJECT/MALIK_ABDULREHMAN_31_VP_PROJECT.csproj", "MALIK_ABDULREHMAN_31_VP_PROJECT/"]
RUN dotnet restore "./MALIK_ABDULREHMAN_31_VP_PROJECT/MALIK_ABDULREHMAN_31_VP_PROJECT.csproj"
COPY . .
WORKDIR "/src/MALIK_ABDULREHMAN_31_VP_PROJECT"
RUN dotnet build "./MALIK_ABDULREHMAN_31_VP_PROJECT.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
# Publish the app to the /app/publish folder. Do not produce a platform-specific app host to keep the image smaller.
RUN dotnet publish "./MALIK_ABDULREHMAN_31_VP_PROJECT.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
# Copy published output from the previous stage
COPY --from=publish /app/publish .

# Default entrypoint runs the dotnet assembly
ENTRYPOINT ["dotnet", "MALIK_ABDULREHMAN_31_VP_PROJECT.dll"]
