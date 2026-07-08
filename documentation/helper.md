# BeerCounter helper

Guiao rapido com os comandos principais do projeto.

## User secrets

Listar secrets:

```powershell
dotnet user-secrets list --project .\BeerCounter.Api\BeerCounter.Api.csproj
```

Definir connection string do Postgres:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=beercounter;Username=postgres;Password=your_password" --project .\BeerCounter.Api\BeerCounter.Api.csproj
```

Definir JWT:

```powershell
dotnet user-secrets set "Jwt:Key" "replace-with-a-long-random-secret-key" --project .\BeerCounter.Api\BeerCounter.Api.csproj
dotnet user-secrets set "Jwt:Issuer" "BeerCounter" --project .\BeerCounter.Api\BeerCounter.Api.csproj
dotnet user-secrets set "Jwt:Audience" "BeerCounterApp" --project .\BeerCounter.Api\BeerCounter.Api.csproj
```

Ativar criacao automatica da base de dados/tabelas em desenvolvimento:

```powershell
dotnet user-secrets set "Database:EnsureCreated" "true" --project .\BeerCounter.Api\BeerCounter.Api.csproj
```

Desativar `EnsureCreated` quando usares migrations:

```powershell
dotnet user-secrets set "Database:EnsureCreated" "false" --project .\BeerCounter.Api\BeerCounter.Api.csproj
```

## EF migrations

Instalar ferramenta:

```powershell
dotnet tool install --global dotnet-ef
```

Criar migration:

```powershell
dotnet ef migrations add InitialCreate --project .\BeerCounter.Infrastructure\BeerCounter.Infrastructure.csproj --startup-project .\BeerCounter.Api\BeerCounter.Api.csproj --context AppDbContext --output-dir Migrations
```

Aplicar migrations:

```powershell
dotnet ef database update --project .\BeerCounter.Infrastructure\BeerCounter.Infrastructure.csproj --startup-project .\BeerCounter.Api\BeerCounter.Api.csproj --context AppDbContext
```

Listar migrations:

```powershell
dotnet ef migrations list --project .\BeerCounter.Infrastructure\BeerCounter.Infrastructure.csproj --startup-project .\BeerCounter.Api\BeerCounter.Api.csproj --context AppDbContext
```

Gerar script SQL para servidor:

```powershell
dotnet ef migrations script --idempotent --project .\BeerCounter.Infrastructure\BeerCounter.Infrastructure.csproj --startup-project .\BeerCounter.Api\BeerCounter.Api.csproj --context AppDbContext --output .\beercounter-migrations.sql
```

## Docker no servidor

Build local da imagem:

```powershell
docker build -t beercounter-api:latest -f .\BeerCounter.Api\Dockerfile .
```

Exportar imagem:

```powershell
docker save beercounter-api:latest -o .\beercounter-api.tar
```

Enviar imagem para o servidor:

```powershell
scp .\beercounter-api.tar user@your-server:/tmp/beercounter-api.tar
```

Atualizar container no servidor:

```powershell
ssh user@your-server "docker load -i /tmp/beercounter-api.tar"
ssh user@your-server "docker stop beercounter-api || true"
ssh user@your-server "docker rm beercounter-api || true"
ssh user@your-server "docker run -d --restart unless-stopped --name beercounter-api -p 8080:8080 --env-file /opt/beercounter/api.env beercounter-api:latest"
```

Ver logs:

```powershell
ssh user@your-server "docker logs -f beercounter-api"
```
