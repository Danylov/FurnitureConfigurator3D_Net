# FurnitureConfigurator3D

## About

REST API for a furniture catalog with prices and room layouts. Items are placed in a 3D room: they snap to walls and are pushed apart on collision, and reports show prices by category and the total cost of a layout. A key feature is a demonstration of the three EF Core approaches to loading related data: eager loading (Include), explicit loading (Entry().Collection().Load) and lazy loading (proxies), each used where it fits best and explained in a comment: eager when reading a layout with its items, explicit when deleting a layout, lazy when reading a single placed item (see Loading related data). The geometry and furniture placement logic live in a separate project without any external packages (FurnitureConfigurator3D.Domain); the ASP.NET Core Minimal API uses it and stores data in MySQL with EF Core.

## How to try the application (step by step)

No programming knowledge is needed, and the .NET SDK does not have to be installed. The instructions are for Windows 10 or 11; the first start takes about 10 to 15 minutes, mostly because of the downloads. An internet connection is required.

1. **Install Docker Desktop** (it runs the database and the application): https://www.docker.com/products/docker-desktop/. Start it and wait until its window shows **Engine running**.
2. **Download the project**: on its GitHub page press the green button **Code**, then **Download ZIP**. Right-click the downloaded file and choose **Extract All**.
3. **Open a command window in the project folder**: open the extracted folder in File Explorer (the right folder contains the file `docker-compose.yml`), click the address bar at the top, type `cmd` and press **Enter**.
4. **Start everything with one command**: type it and press **Enter**. Wait for the line `Application started` and leave this window open.

   ```bash
   docker compose up --build
   ```

5. **Open the demo page** in a browser: http://localhost:5090. It already shows the furniture catalog, the demo room "Demo room" (a dining table, two oak chairs and a floor lamp) and two reports.
6. **Try it** (details in "Demo UI" below):
   1. in the section **Catalog** type `chair` in **Search** and press **Search**: only the chairs are left in the table;
   2. in the section **Layout sandbox** press **Preset: push chair into table**: the chair is moved into the table and pushed out of it (*Pushed by collision: Yes*);
   3. press **Preset: move table to the wall**: the table snaps to the back wall and turns to face the room (*Snapped to wall: Yes*);
   4. in the form **Add item** choose a product, enter X = 2 and Z = 2 and press **Add item**: a green message shows the added item; enter X = 10 and press **Add item** again: a red message says that the point is outside the room;
   5. in the section **Reports** press **Layout cost (SQL view)**: the number of items and the total cost of the room have grown;
   6. press **Reset demo layout** to put the demo room back to its initial state;
   7. optionally, open http://localhost:5090/swagger to see all the requests that the application offers.
7. **Stop the application**: click the command window and press **Ctrl+C**, then type `docker compose down`. Your data is kept; to delete it and start with the initial data again, type `docker compose down -v` instead.

### If something goes wrong

| What you see | What to do |
| --- | --- |
| `docker` "is not recognized" | Docker Desktop is not installed, or the command window was opened before the installation. Install it, close the window and repeat step 3. |
| An error mentioning `dockerDesktopLinuxEngine` | Docker Desktop is not running. Start it, wait for **Engine running** and repeat step 4. |
| `port is already allocated` or `address already in use` | Another program uses the port 5090 or 3306 (for example, a locally installed MySQL, or the application is already running). Close that program and repeat step 4. |
| The page does not open | Wait until the line `Application started` appears in the command window, then refresh the page. |

## Roadmap

- **Stage A.** Furniture placement logic: 3D math, collections, business logic
- **Stage B.** Minimal API, MySQL and DI
- **Stage C.** LINQ and SQL
- **Stage D.** Strategies for loading related data in EF Core (key stage)
- **Stage E.** Simple web UI for demonstration
- **Stage F.** Running in Docker

## Run

**With one command (Docker).** Only Docker is needed, no .NET SDK:

```
docker compose up --build
```

Then open http://localhost:5090 (the demo page, see Demo UI) or http://localhost:5090/swagger. To stop and delete the data: `docker compose down -v`.

**For development.** The database runs in Docker, the application from the .NET SDK:

```
docker compose up -d db
dotnet run --project src/FurnitureConfigurator3D.Api
```

The address is the same: http://localhost:5090. The two ways cannot run at the same time, because they use the same port.

## Demo UI

A simple web page to try the API without writing any requests: start the application (see Run) and open **http://localhost:5090**. The page is served by the API itself and only calls its endpoints; all calculations are done on the server. Everything is loaded automatically when the page opens.

### Parts of the page

| Part | What it is for |
|---|---|
| **Header** | Short description of the project and links to Swagger UI (all endpoints) and the health check. |
| **Catalog** | Browse the furniture catalog. Filter by category, price range (min / max) and text in the name, then press **Search**. The table shows each product with its category, price, size (width × depth × height, m) and kind (chair, table or lamp). |
| **Layout sandbox** | Work with a room (layout): see its items and move them. Moving is the main feature of the project: the server puts the item to the requested point and then corrects its position by the placement rules (see below). |
| **Reports** | Two read-only reports, loaded when the page opens; the buttons load them again (e.g. after adding an item). **Price by category**: for each category the number of products and their minimum, maximum and average price. **Layout cost (SQL view)**: for each layout the number of placed items and their total price (read from the database view `v_layout_cost`). |
| **Last request** (bottom) | The last request the page sent (`GET /api/... -> 200 (35 ms)`) and the raw JSON answer of the API, to see exactly what the API returns. |

### Layout sandbox step by step

- **Layout**: choose a room. The table below shows its items: id, product, kind, position on the floor (X, Z in meters) and rotation in degrees. The demo room "Demo room" (6 × 5 m) holds a dining table, two oak chairs and a floor lamp.
- **Add item**: choose a product, enter the point (X, Z) and press **Add item**. The server refuses a point outside the room or an item over the limit, and the page shows the reason in red.
- **Move**: choose an item, enter the target point (X, Z) and press **Move**. The result shows where the item really ended up, its rotation and whether it **snapped to a wall** or was **pushed by collision**. The rules applied by the server:
  - an item closer than 0.3 m to a wall is pushed flush against it and turned with its back to the wall (chairs do not snap);
  - an item that overlaps another item is pushed out of it (lamps do not collide);
  - an item that sticks out of the room is moved back inside; a target point outside the room is refused.
- **Presets** show the rules in one click; press them in this order on the demo room:
  1. **Preset: push chair into table**: an oak chair is moved into the dining table and pushed out of it (*Pushed by collision: Yes*);
  2. **Preset: move table to the wall**: the dining table is moved close to the back wall, snaps to it and turns to face the room (*Snapped to wall: Yes*, Z ≈ 4.55).
- **Reset demo layout**: puts the demo room back to its initial state (initial positions, added items removed), so the presets can be tried again. Other layouts are not changed. To reset all data, use `docker compose down -v`.

### Screenshots

**Catalog**: the catalog filtered by the category Chairs and the price range from 30 to 140.

![Catalog](docs/ui-catalog.png)

**Layout sandbox**: the demo room after **Preset: move table to the wall**; the table has snapped to the back wall.

![Layout sandbox](docs/ui-layout-sandbox.png)

**Reports**: the price statistics of the categories and the cost of every layout.

![Reports](docs/ui-reports.png)

**Last request**: the last request of the page and the raw JSON answer of the API.

![Last request](docs/ui-last-request.png)

## Configuration flags

Startup behavior is controlled by configuration flags, not by the environment name.

| Flag | Environment variable | `appsettings.json` | `Development` | `Testing` | Meaning |
|---|---|---|---|---|---|
| `Swagger:Enabled` | `Swagger__Enabled` | `false` | `true` | `false` | Serve Swagger UI at `/swagger` |
| `Database:MigrateOnStartup` | `Database__MigrateOnStartup` | `false` | `true` | `true` | Prepare the database at startup: apply migrations (MySQL) or create it with the seed data (InMemory) |
| `Database:Provider` | `Database__Provider` | `MySql` | `MySql` | `InMemory` | Which database to use: `MySql` or `InMemory` |

In environment variables a double underscore replaces the colon. Other settings are overridden the same way, e.g. `ConnectionStrings__Default` and `Layout__SnapThreshold`.

## Tests

Two kinds of tests live in `tests/FurnitureConfigurator3D.Tests`:

- **Unit tests of the furniture placement logic** (`Geometry/`, `Objects/`, `Collision/`, `Snapping/`, `Scenes/`, `Exceptions/`): plain classes, no database.
- **Integration tests of the Api** (`Api/`): real HTTP requests to the whole application started inside the test process by `ApiFactory`. The application runs in the `Testing` environment, so `appsettings.Testing.json` chooses the database, just like `appsettings.Development.json` does for development.

| Database for the tests | How to run | Notes |
|---|---|---|
| InMemory (default) | `dotnet test` | Fast, no Docker or MySQL needed |
| MySQL | `docker compose up -d db`, then `dotnet test` with `Database__Provider=MySql` | Separate database `furnitureconfigurator3d_tests` (created by the migration), the working data is not touched. Its connection string in `appsettings.Testing.json` uses the `root` user: `lab` may only access the working database, while the migration has to create the test database |

The InMemory database is not MySQL: no SQL is executed, relational constraints are not enforced and there are no views. Features that depend on them (the SQL view report, SQL command counts) need the MySQL mode.

To write an integration test, take the shared fixture and use its HTTP client (example: `Api/ApiTests.cs`):

```csharp
public sealed class MyTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task GetCategories_ReturnsThree()
    {
        var categories = await _client.GetFromJsonAsync<List<CategoryDto>>("/api/catalog/categories");
        Assert.Equal(3, categories!.Count);
    }
}
```

## Catalog API

`GET /api/catalog/categories` and `GET /api/catalog/{id:int}` do not conflict: the `int` constraint matches only numbers, so the word `categories` never reaches the `{id}` route.

## IoC container

The IoC (inversion of control) container of ASP.NET Core creates objects and gives them their dependencies, so classes do not create what they use themselves. At startup `Program.cs` registers services in `builder.Services`, choosing a lifetime for each:

- **Transient**: a new instance every time it is requested (light services without state).
- **Scoped**: one instance per HTTP request, shared by everything that handles this request.
- **Singleton**: one instance for the whole lifetime of the application.

In Minimal API the container fills the parameters of an endpoint handler by type: `(int id, ILayoutService service, CancellationToken cancellationToken)` gets `id` from the route, `service` from the container and the token from ASP.NET Core. A service gets its own dependencies through its constructor in the same way.

The Options pattern turns a configuration section into a typed class: `Configure<LayoutOptions>(builder.Configuration.GetSection("Layout"))` binds the `Layout` section of `appsettings.json` to `LayoutOptions`, and `LayoutService` receives the values as `IOptions<LayoutOptions>`.

Services of this project: Scoped `ICatalogService`, `ILayoutService`, `IReportService` and `AppDbContext`, because they work with one database context per request; Singleton the options; Transient `IMovableFactory` (commit 15), a light service without state. Singleton would be more correct for it (no state, no dependencies); Transient is used on purpose to show all three lifetimes.

## LINQ and SQL

`GET /api/reports/price-by-category` returns the price statistics of every category. The LINQ query in `ReportService`:

```csharp
db.Categories
    .Join(db.CatalogItems, c => c.Id, i => i.CategoryId, (c, i) => new { c.Name, i.Price })
    .GroupBy(x => x.Name)
    .Select(g => new { CategoryName = g.Key, ItemCount = g.Count(), MinPrice = g.Min(x => x.Price),
                       MaxPrice = g.Max(x => x.Price), AvgPrice = g.Average(x => x.Price) })
    .OrderBy(r => r.CategoryName)
```

The SQL generated by EF Core, taken from the log (`Logging:LogLevel:Microsoft.EntityFrameworkCore.Database.Command = Information` in `appsettings.Development.json`):

```sql
SELECT `c`.`Name` AS `CategoryName`, COUNT(*) AS `ItemCount`, MIN(`c0`.`Price`) AS `MinPrice`, MAX(`c0`.`Price`) AS `MaxPrice`, AVG(`c0`.`Price`) AS `AvgPrice`
FROM `Categories` AS `c`
INNER JOIN `CatalogItems` AS `c0` ON `c`.`Id` = `c0`.`CategoryId`
GROUP BY `c`.`Name`
ORDER BY `c`.`Name`
```

Every LINQ call has a direct SQL counterpart: `Join` becomes `INNER JOIN`, `GroupBy` becomes `GROUP BY`, `Count`/`Min`/`Max`/`Average` become the aggregate functions and `OrderBy` becomes `ORDER BY`. The whole report is computed by the database in one query, so only three rows (one per category) come back; only the rounding of the average is done in C#.

`GET /api/reports/layout-cost` returns the number of items and their total price for every layout. Here the aggregate lives in the database: the migration `AddLayoutCostView` creates the SQL view `v_layout_cost` (`LEFT JOIN` of layouts, placed items and catalog items with `COUNT` and `COALESCE(SUM(...), 0)`), and EF Core reads it as a keyless entity (`HasNoKey().ToView("v_layout_cost")`), like a table without a primary key:

```sql
SELECT `v`.`LayoutId`, `v`.`LayoutName`, CAST(`v`.`ItemCount` AS signed), `v`.`TotalCost`
FROM `v_layout_cost` AS `v`
ORDER BY `v`.`LayoutId`
```

When to choose which:

- **A view** suits an aggregate that is stable and needed in several places (other queries, reports, tools working with the database directly): the logic is written once in SQL and lives in the database, and EF only reads the result. The price is that the SQL is outside C#, is changed only by a migration and is not supported by the InMemory test database.
- **LINQ** (the price report above) suits a query that belongs to one feature of the application: it is written in C#, checked by the compiler, changes together with the code and works with any EF provider.

## Loading related data

**This project uses all three EF Core strategies for loading related data — eager, explicit and lazy loading — each where it fits best, with a comment in the code explaining the choice.**

The strategies differ in *when* the related data (for example the items of a layout) is loaded:

- **Eager loading**: together with the main entity, in the same query (`Include`).
- **Explicit loading**: later, by an explicit call in the code, when it turns out to be needed.
- **Lazy loading**: automatically, on the first access to the navigation property.

### Eager loading

The code says in advance which related data it will need (`Include`, and `ThenInclude` for the next level), and EF Core loads it together with the main entity in one SQL query with JOINs. When the code then reads, for example, `item.CatalogItem.Name`, everything is already in memory.

It fits when the related data is always needed, and for every row: then one query is better than asking for each row separately. In this project every place that loads related data together with its parent uses it, and a comment starting with `Eager loading:` explains why:

- `CatalogService.GetCategoryAsync`: a category with all its items;
- `CatalogService.GetPlacementsAsync`: a catalog item with its placements and their layouts;
- `LayoutService.GetAsync`: a layout with its items and their products;
- `LayoutService.MoveItemAsync`: a layout with all items and their products, to build the room for moving an item;

```csharp
Layout? layout = await db.Layouts
    .AsNoTracking()
    .Include(l => l.Items)
    .ThenInclude(p => p.CatalogItem)
    .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);
```

Drawback: one big JOIN repeats the columns of the parent in every row (here the layout's columns once per item), and with several collections in one query the number of rows multiplies. For collections EF Core offers `AsSplitQuery()`, which loads each collection with its own query instead.

### Explicit loading

The main entity is loaded first, without its related data. Later, when the code decides that the related data is needed, it loads it with an explicit call: `db.Entry(entity).Collection(...)` for a collection or `db.Entry(entity).Reference(...)` for a single navigation, followed by `LoadAsync`. EF Core then fills the navigation property of the already loaded entity.

It fits when the related data is needed only in some cases, and the code learns which case it is only after the main entity is loaded. In this project it is used in `LayoutService.DeleteAsync`: the layout is found first, and its items are loaded only if the layout exists (they are loaded so that EF Core deletes them together with the layout, also in the InMemory test database, which has no cascade delete). For a missing layout nothing more is loaded at all.

```csharp
Layout? layout = await db.Layouts.FindAsync([id], cancellationToken);
if (layout is null)
{
    return false;
}

await db.Entry(layout).Collection(l => l.Items).LoadAsync(cancellationToken);
db.Layouts.Remove(layout);
await db.SaveChangesAsync(cancellationToken);
```

`Collection(...).Query()` returns the query behind the navigation, so `Where` or `Include` can be added before loading, for example to load only some of the items; this project does not need it.

### Lazy loading

Only the main entity is loaded. Its related data is loaded by EF Core automatically, at the moment the code first reads the navigation property; the code itself does not ask for it.

How it is turned on: the package `Microsoft.EntityFrameworkCore.Proxies` and `UseLazyLoadingProxies()` in the registration of `AppDbContext`. EF Core then creates proxy subclasses of the entities that override the navigation properties, so the navigations must be `virtual` and the entity classes must not be `sealed`. It works only for tracked entities (not with `AsNoTracking`).

It is used in `LayoutService.GetItemAsync`: the placed item is found by `FindAsync` without `Include`, and its room (`item.Layout`) and product (`item.CatalogItem`) are loaded on their first access. For one object this is the simplest code, and the two small extra queries are acceptable.

```csharp
PlacedItem? item = await db.PlacedItems.FindAsync([itemId], cancellationToken);
// ...
string roomName = item.Layout.Name; // here EF Core loads the layout
```

Risks:

- **Hidden queries**: a query is sent by a simple property access, which is easy to miss when reading the code. Lazy loading is turned on for the whole context, so every other place in this project reads navigations only after `Include`, through `Select` or with `AsNoTracking`.
- **N+1**: in a loop over a list every element sends its own query (1 query for the list + N for the elements), so lazy loading must not be used for lists.
- **Synchronous calls**: EF Core loads a lazy navigation synchronously, which blocks the thread inside an async method. This is the only synchronous database access in the project, accepted on purpose to show the technique.

### Summary

| Strategy | How it is used in the code | Where in the project | Why there |
|---|---|---|---|
| Eager | `Include` / `ThenInclude` in the query | `CatalogService.GetCategoryAsync`, `GetPlacementsAsync`; `LayoutService.GetAsync`, `MoveItemAsync` | The related data is always needed, for every row: one query with JOINs instead of one per row |
| Explicit | `db.Entry(entity).Collection(...).LoadAsync()` after the main query | `LayoutService.DeleteAsync` | The items are needed only if the layout exists, so they are loaded after this check |
| Lazy | `virtual` navigations + `UseLazyLoadingProxies()`; loaded on first access | `LayoutService.GetItemAsync` | One object: the simplest code, two small extra queries are acceptable |

## Async and cancellation

All input/output operations (database queries, saving, migrations at startup) are asynchronous, and such methods have the suffix `Async`. The request-abort `CancellationToken` comes into the endpoint handler, is passed to the service and goes down to the SQL command (`ToListAsync(cancellationToken)`, `SaveChangesAsync(cancellationToken)`), so when the client drops the connection, the needless database query is cancelled. Checked in the code: a search of the solution for `Async(` calls without a token and for `CancellationToken.None` finds nothing extra (exceptions only in `Program.cs` and the tests). The only synchronous database access is lazy loading in `LayoutService.GetItemAsync` (see Loading related data): EF Core loads the navigations synchronously on first access; this is done on purpose to show lazy loading.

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
