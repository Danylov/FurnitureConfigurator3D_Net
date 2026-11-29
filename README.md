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

## Limitations

- Bounding boxes (AABB) do not take an object's rotation into account.
- Collisions are checked only at the final position, so a thin object moved with a very large step can "jump over" a neighbor.
- Keeping an object inside the room is done after collisions, so an object pushed into a wall by a neighbor and brought back inside may overlap that neighbor slightly again.
