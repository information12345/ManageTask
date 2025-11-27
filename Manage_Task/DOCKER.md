# ManageTask API - Docker Setup

## Prerequisites

- Docker Desktop installed
- Docker Compose installed

## Quick Start

### Production Environment

1. **Build and run with docker-compose:**

```bash
docker-compose up -d
```

2. **Access the application:**

- API: http://localhost:5000
- Swagger: http://localhost:5000/swagger
- Health Check: http://localhost:5000/health

3. **SQL Server Connection:**

- Server: localhost,1433
- Database: manage_task
- User: sa
- Password: YourStrong@Password123

4. **Stop the application:**

```bash
docker-compose down
```

5. **Stop and remove volumes (database data):**

```bash
docker-compose down -v
```

### Development Environment

1. **Run with hot-reload:**

```bash
docker-compose -f docker-compose.dev.yml up
```

2. **Access the application:**

- API: http://localhost:5001

3. **SQL Server Connection:**

- Server: localhost,1434
- Database: manage_task_dev
- User: sa
- Password: Dev@Password123

## Database Migrations

### Apply migrations to Docker SQL Server:

```bash
# Production
docker-compose exec api dotnet ef database update --project /app

# Development
docker-compose -f docker-compose.dev.yml exec api dotnet ef database update --project /src/ManageTask.Infrastructure --startup-project /src/Manage_Task
```

### Create new migration (Development only):

```bash
docker-compose -f docker-compose.dev.yml exec api dotnet ef migrations add MigrationName --project /src/ManageTask.Infrastructure --startup-project /src/Manage_Task
```

## Docker Commands

### View logs:

```bash
# All services
docker-compose logs -f

# Specific service
docker-compose logs -f api
docker-compose logs -f sqlserver
```

### Rebuild containers:

```bash
docker-compose up -d --build
```

### Execute commands in container:

```bash
# Access API container
docker exec -it managetask-api bash

# Access SQL Server
docker exec -it managetask-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "YourStrong@Password123"
```

## Environment Variables

### API Container

- `ASPNETCORE_ENVIRONMENT`: Development/Production
- `ASPNETCORE_URLS`: http://+:8080
- `ConnectionStrings__DefaultConnection`: SQL Server connection string
- `JwtSettings__SecretKey`: JWT secret key
- `JwtSettings__Issuer`: JWT issuer
- `JwtSettings__Audience`: JWT audience
- `JwtSettings__ExpiryInMinutes`: Token expiry time

### SQL Server Container

- `ACCEPT_EULA`: Y (accept license)
- `SA_PASSWORD`: SA user password
- `MSSQL_PID`: Express/Developer/Standard

## Volumes

- `sqlserver_data`: Persistent SQL Server database files
- `./logs`: Application logs (mounted from host)

## Network

- `managetask-network`: Bridge network for service communication

## Health Checks

### API Health Check

```bash
curl http://localhost:5000/health
```

### SQL Server Health Check

```bash
docker exec managetask-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "YourStrong@Password123" -Q "SELECT 1"
```

## Troubleshooting

### API can't connect to SQL Server:

1. Wait for SQL Server to be healthy: `docker-compose logs sqlserver`
2. Check connection string in docker-compose.yml
3. Verify network connectivity: `docker network inspect managetask-network`

### Port already in use:

Change port mapping in docker-compose.yml:

```yaml
ports:
  - "5002:8080" # Change 5000 to 5002
```

### Database not initialized:

Run migrations manually:

```bash
docker-compose exec api dotnet ef database update
```

## Security Notes

⚠️ **Important for Production:**

1. Change default SA_PASSWORD in docker-compose.yml
2. Use secrets management for sensitive data
3. Update JWT SecretKey
4. Enable HTTPS
5. Use production-grade SQL Server edition
6. Implement proper backup strategy
