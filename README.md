# PowerInpadStore

## How to Run Project

There are multiple ways to run this project using two pre-configured environments `local` and `docker`.  The `appsettings.json` files are configured to run the projects in different ways and connect different application logging mechanisms.

### DOTNET CLI

We don't use local startup. The instructions will be added later.

### DOCKER COMPOSE

Docker compose makes it easier to start multiple containers at one time and manage their configuration from one file (`docker-compose.yml`).

- Api - http://localhost:10000
- Web - http://localhost:3005/main
- Nginx - http://localhost:80
- RabbitMQ - http://localhost:15672
- Redis http://localhost:6379
- PostgreSQL http://localhost:54321
 
To start the Containers. Use `docker-compose.override.yml` for dev environment.

``` bash
docker compose -f docker-compose.yml -f docker-compose.override.yml build
```

``` bash
docker compose -f docker-compose.yml -f docker-compose.override.yml up -d
```

or

``` bash
docker compose -f docker-compose.yml -f docker-compose.override.yml up --build -d
```

To shut down the containers

``` bash
docker compose -f docker-compose.yml -f docker-compose.override.yml down
```
