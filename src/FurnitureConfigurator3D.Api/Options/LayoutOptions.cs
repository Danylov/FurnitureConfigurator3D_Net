namespace FurnitureConfigurator3D.Api.Options;

// Settings of layouts, read from the "Layout" section of the configuration (appsettings.json) with the Options pattern:
// Program.cs binds the section with Configure<LayoutOptions>(...), and services get the values as IOptions<LayoutOptions>.
// Like any setting, a value can be overridden by an environment variable, e.g. Layout__MaxItemsPerLayout=100.
public sealed class LayoutOptions
{
    // Name of the configuration section bound to this class.
    public const string SectionName = "Layout";

    // How close to a wall (in meters) a moved item must be to snap to it; used when an item is moved (commit 15).
    public float SnapThreshold { get; init; } = 0.3f;

    // How many items one layout may hold; adding one more answers 409.
    public int MaxItemsPerLayout { get; init; } = 50;
}
