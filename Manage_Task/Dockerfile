# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files
COPY ["Manage_Task/ManageTask.API.csproj", "Manage_Task/"]
COPY ["ManageTask.Application/ManageTask.Application.csproj", "ManageTask.Application/"]
COPY ["ManageTask.Domain/ManageTask.Domain.csproj", "ManageTask.Domain/"]
COPY ["ManageTask.Infrastructure/ManageTask.Infrastructure.csproj", "ManageTask.Infrastructure/"]

# Restore dependencies
RUN dotnet restore "Manage_Task/ManageTask.API.csproj"

# Copy all source code
COPY . .

# Build the application
WORKDIR "/src/Manage_Task"
RUN dotnet build "ManageTask.API.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "ManageTask.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Install curl for health checks
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Create non-root user
RUN addgroup --system --gid 1001 appuser && \
    adduser --system --uid 1001 --gid 1001 appuser

# Copy published files
COPY --from=publish /app/publish .

# Create logs directory and set permissions
RUN mkdir -p /app/logs && chown -R appuser:appuser /app

# Switch to non-root user
USER appuser

# Expose ports
EXPOSE 8080
EXPOSE 8081

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
    CMD curl -f http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "ManageTask.API.dll"]
