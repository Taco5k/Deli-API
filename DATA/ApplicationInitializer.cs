using Deli.DATA;
using Microsoft.EntityFrameworkCore;

public class ApplicationInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<DataContext>();

        // Apply pending migrations before seeding so a fresh database works
        await dbContext.Database.MigrateAsync();

        // Perform your seeding operations here
        var permissionSeeder = scope.ServiceProvider.GetService<PermissionSeeder>();
        permissionSeeder?.SeedPermissions();
        
        var roles = scope.ServiceProvider.GetService<RoleSeeder>();
        roles?.AddRole();
        
        var appsettingsSeeder = scope.ServiceProvider.GetService<AppsettingsSeeder>();
        appsettingsSeeder?.SeedAppsettings();
        
        var govermantSeeder = scope.ServiceProvider.GetService<GovernorateSeeder>();
        govermantSeeder?.SeedGovernorates();
        var refNumberSeeder = scope.ServiceProvider.GetService<RefNumberSeeder>();
        refNumberSeeder?.AddRefNumber();

    }
}