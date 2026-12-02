using FurnitureConfigurator3D.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace FurnitureConfigurator3D.Api.Data;

// EF Core database context: the entry point to the database. Options (provider, connection string)
// come from the DI registration in Program.cs: AddDbContext with UseMySql or UseInMemoryDatabase,
// chosen by the Database:Provider flag.
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    // Tables of the database: each DbSet is queried with LINQ, which EF Core translates to SQL for MySQL
    // (the InMemory provider runs the query in memory).
    public DbSet<Category> Categories => Set<Category>();

    public DbSet<CatalogItem> CatalogItems => Set<CatalogItem>();

    public DbSet<Layout> Layouts => Set<Layout>();

    public DbSet<PlacedItem> PlacedItems => Set<PlacedItem>();

    // Describes the model with the Fluent API: column limits, indexes, relations and seed data.
    // EF Core builds the model once and uses it for queries and for creating migrations.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Category: required name up to 60 characters; a unique index forbids two categories with the same name.
        modelBuilder.Entity<Category>(category =>
        {
            category.Property(c => c.Name).IsRequired().HasMaxLength(60);
            category.HasIndex(c => c.Name).IsUnique();
        });

        // CatalogItem: required name and kind, price as DECIMAL(10, 2) (exact money, two digits after the point).
        modelBuilder.Entity<CatalogItem>(item =>
        {
            item.Property(i => i.Name).IsRequired().HasMaxLength(100);
            item.Property(i => i.Price).HasPrecision(10, 2);
            item.Property(i => i.Kind).IsRequired().HasMaxLength(20);

            // Category 1-* CatalogItem (Category.Items <-> CatalogItem.Category).
            // Restrict: a category that still has catalog items cannot be deleted.
            item.HasOne(i => i.Category)
                .WithMany(c => c.Items)
                .HasForeignKey(i => i.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Layout: required name up to 100 characters.
        modelBuilder.Entity<Layout>(layout =>
        {
            layout.Property(l => l.Name).IsRequired().HasMaxLength(100);

            // CreatedAt is always UTC. MySQL datetime keeps no time zone, so EF Core would read the value back
            // with DateTimeKind.Unspecified and JSON would show it without "Z". The converter writes the value as is
            // and marks the value read from the database as UTC.
            layout.Property(l => l.CreatedAt)
                .HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

            // Layout 1-* PlacedItem (Layout.Items <-> PlacedItem.Layout).
            // Cascade: deleting a layout deletes all items placed in it.
            layout.HasMany(l => l.Items)
                .WithOne(p => p.Layout)
                .HasForeignKey(p => p.LayoutId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // CatalogItem 1-* PlacedItem (CatalogItem.PlacedItems <-> PlacedItem.CatalogItem).
        // Restrict: a catalog item that is placed in some layout cannot be deleted.
        modelBuilder.Entity<PlacedItem>(placed =>
        {
            placed.HasOne(p => p.CatalogItem)
                .WithMany(i => i.PlacedItems)
                .HasForeignKey(p => p.CatalogItemId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // The SQL view v_layout_cost as a keyless entity: HasNoKey because a view row has no primary key,
        // ToView so that EF Core reads it from the view and the migrations never try to create a table for it.
        modelBuilder.Entity<LayoutCostRow>().HasNoKey().ToView("v_layout_cost");

        SeedData(modelBuilder);
    }

    // Initial data (HasData). It becomes part of the model, so the migration inserts it into the tables.
    // Ids are fixed: EF Core needs explicit keys for seed data.
    private static void SeedData(ModelBuilder modelBuilder)
    {
        // Three categories of the catalog.
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Chairs" },
            new Category { Id = 2, Name = "Tables" },
            new Category { Id = 3, Name = "Lamps" });

        // Six catalog items, two per category; sizes are in meters (Width along X, Depth along Z, Height along Y).
        modelBuilder.Entity<CatalogItem>().HasData(
            new CatalogItem { Id = 1, Name = "Oak chair", CategoryId = 1, Price = 49.90m, Width = 0.45f, Depth = 0.45f, Height = 0.9f, Kind = "chair" },
            new CatalogItem { Id = 2, Name = "Lounge chair", CategoryId = 1, Price = 129.00m, Width = 0.7f, Depth = 0.7f, Height = 0.85f, Kind = "chair" },
            new CatalogItem { Id = 3, Name = "Dining table", CategoryId = 2, Price = 299.00m, Width = 1.6f, Depth = 0.9f, Height = 0.75f, Kind = "table" },
            new CatalogItem { Id = 4, Name = "Coffee table", CategoryId = 2, Price = 89.50m, Width = 1.0f, Depth = 0.6f, Height = 0.45f, Kind = "table" },
            new CatalogItem { Id = 5, Name = "Floor lamp", CategoryId = 3, Price = 59.00m, Width = 0.3f, Depth = 0.3f, Height = 1.6f, Kind = "lamp" },
            new CatalogItem { Id = 6, Name = "Desk lamp", CategoryId = 3, Price = 24.90m, Width = 0.2f, Depth = 0.2f, Height = 0.4f, Kind = "lamp" });

        // Demo layout: a 6 × 5 m room.
        // CreatedAt is a fixed value: DateTime.UtcNow here would change the model, and every new migration would update the seed.
        modelBuilder.Entity<Layout>().HasData(
            new Layout { Id = 1, Name = "Demo room", CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc), RoomWidth = 6f, RoomDepth = 5f });

        // Items of the demo layout: a dining table in the middle, two oak chairs and a floor lamp; no rotation.
        modelBuilder.Entity<PlacedItem>().HasData(
            new PlacedItem { Id = 1, LayoutId = 1, CatalogItemId = 3, X = 3f, Z = 2.5f, RotationY = 0f },
            new PlacedItem { Id = 2, LayoutId = 1, CatalogItemId = 1, X = 1.5f, Z = 1.0f, RotationY = 0f },
            new PlacedItem { Id = 3, LayoutId = 1, CatalogItemId = 1, X = 4.5f, Z = 4.0f, RotationY = 0f },
            new PlacedItem { Id = 4, LayoutId = 1, CatalogItemId = 5, X = 0.5f, Z = 4.5f, RotationY = 0f });
    }
}
