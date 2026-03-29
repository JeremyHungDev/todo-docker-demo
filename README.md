# Todo Docker Demo

A minimal ASP.NET Core Web API for teaching Dockerfile basics.

## Prerequisites

- Docker
- A running PostgreSQL instance
- Postman (for testing)

## Build the image

```bash
cd TodoApi
docker build -t todoapi:local .
```

## Run the container

Pass database credentials as environment variables at runtime — never hardcode secrets in the Dockerfile.

```bash
docker run -p 5000:8080 \
  -e ConnectionStrings__DefaultConnection="Host=<DB_HOST>;Port=5432;Database=tododb;Username=postgres;Password=<PASSWORD>" \
  todoapi:local
```

The API is now available at `http://localhost:5000`.

## API Endpoints

| Method | URL | Description |
|--------|-----|-------------|
| GET | `/api/todo` | Get all todos |
| GET | `/api/todo/{id}` | Get todo by ID |
| POST | `/api/todo` | Create todo |
| PUT | `/api/todo/{id}` | Update todo |
| DELETE | `/api/todo/{id}` | Delete todo |

## POST body example

```json
{
  "title": "Buy milk",
  "isCompleted": false
}
```

## Key Docker Teaching Points

| Concept | Where |
|---------|-------|
| Base image selection (sdk vs aspnet) | `FROM` lines |
| Layer caching with .csproj copy first | `COPY *.csproj` + `RUN dotnet restore` |
| Multi-stage build | `AS build` + second `FROM` |
| EXPOSE is documentation, not port mapping | `EXPOSE 8080` comment |
| Secrets via env vars, not Dockerfile | `docker run -e ...` |
