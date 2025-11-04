# --- Base runtime image ---
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Set environment to Production for runtime
ENV ASPNETCORE_ENVIRONMENT=Production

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

RUN dotnet restore "TWeb.Blazor/TWeb.Blazor.csproj"

COPY . .

WORKDIR "/src/TWeb.Blazor"
RUN dotnet build "./TWeb.Blazor.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./TWeb.Blazor.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false
RUN ls /app/publish/wwwroot

FROM base AS final
WORKDIR /app

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "TWeb.Blazor.dll"]
