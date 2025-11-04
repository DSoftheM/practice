# --- Base runtime image ---
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Set environment to Production for runtime
ENV ASPNETCORE_ENVIRONMENT=Production
ENV DOTNET_RUNNING_IN_CONTAINER=true
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false

# --- Build stage ---
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
ARG BUILD_CONFIGURATION=Release

# Copy project files (to leverage layer caching)
COPY ["TWeb.Blazor/TWeb.Blazor.csproj", "TWeb.Blazor/"]
COPY ["TWeb.Services/TWeb.Services.csproj", "TWeb.Services/"]
COPY ["TWeb.Storage/TWeb.Storage.csproj", "TWeb.Storage/"]
COPY ["TWeb.Domain/TWeb.Domain.csproj", "TWeb.Domain/"]
COPY ["TWeb.Common/TWeb.Common.csproj", "TWeb.Common/"]

# Restore dependencies
RUN dotnet restore "TWeb.Blazor/TWeb.Blazor.csproj"

# Copy the rest of the source code
COPY . .

# Build in Release mode
WORKDIR "/src/TWeb.Blazor"
RUN dotnet build "./TWeb.Blazor.csproj" -c $BUILD_CONFIGURATION -o /app/build

# --- Publish stage ---
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./TWeb.Blazor.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# --- Final runtime image ---
FROM base AS final
WORKDIR /app

# Copy published output
COPY --from=publish /app/publish .

# Run the app
ENTRYPOINT ["dotnet", "TWeb.Blazor.dll"]
