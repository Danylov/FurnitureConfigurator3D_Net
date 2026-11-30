# FurnitureConfigurator3D

## About

REST API for a furniture catalog with prices and room layouts. Items are placed in a 3D room: they snap to walls and are pushed apart on collision, and reports show prices by category and the total cost of a layout. A key feature is a demonstration of the three EF Core approaches to loading related data: eager loading (Include), explicit loading (Entry().Collection/Reference().Load) and lazy loading (proxies), each implemented separately and switchable by a strategy parameter. The geometry and placement logic live in a dependency-free Core library; the ASP.NET Core Minimal API uses it and stores data in MySQL with EF Core.

## Roadmap

- **Stage A.** Core: 3D math, generics, collections, business logic
- **Stage B.** Minimal API, MySQL and DI
- **Stage C.** LINQ and SQL
- **Stage D.** Strategies for loading related data in EF Core (key stage)
- **Stage E.** Simple web UI for demonstration
- **Stage F.** Running in Docker

## Run

```
docker compose up -d db
dotnet run --project src/FurnitureConfigurator3D.Api
```

Swagger UI: http://localhost:5090/swagger

## Configuration flags

Startup behavior is controlled by configuration flags, not by the environment name. Both flags are `false` in `appsettings.json` and `true` in `appsettings.Development.json`.

| Flag | Environment variable | Meaning |
|---|---|---|
| `Swagger:Enabled` | `Swagger__Enabled` | Serve Swagger UI at `/swagger` |
| `Database:MigrateOnStartup` | `Database__MigrateOnStartup` | Apply EF Core migrations at startup |

In environment variables a double underscore replaces the colon. Other settings are overridden the same way, e.g. `ConnectionStrings__Default` and `Layout__SnapThreshold`.

## Database

MySQL 8.0 runs in Docker (`docker compose up -d db`). With `Database:MigrateOnStartup` on, the application applies the EF Core migrations at startup; the initial migration creates the tables and seeds the catalog and a demo layout.

```
docker exec -it furnitureconfigurator3d-db mysql -ulab -plab_pass furnitureconfigurator3d -e "SHOW TABLES; SELECT * FROM Categories; SELECT COUNT(*) FROM PlacedItems;"
```

```
+-----------------------------------+
| Tables_in_furnitureconfigurator3d |
+-----------------------------------+
| CatalogItems                      |
| Categories                        |
| Layouts                           |
| PlacedItems                       |
| __EFMigrationsHistory             |
+-----------------------------------+
+----+--------+
| Id | Name   |
+----+--------+
|  1 | Chairs |
|  3 | Lamps  |
|  2 | Tables |
+----+--------+
+----------+
| COUNT(*) |
+----------+
|        4 |
+----------+
```

## Limitations

- Bounding boxes (AABB) do not take an object's rotation into account.
- Collisions are checked only at the final position, so a thin object moved with a very large step can "jump over" a neighbor.
- Keeping an object inside the room is done after collisions, so an object pushed into a wall by a neighbor and brought back inside may overlap that neighbor slightly again.
