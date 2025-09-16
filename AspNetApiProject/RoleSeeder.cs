using Microsoft.AspNetCore.Identity;

//seed the role manager with this info.. rather than database.

public static class RoleSeeder
{
    public static async Task SeedRolesAsync(RoleManager<IdentityRole<Guid>> roleManager)
    {
        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole<Guid>("Admin"));
        }

        if (!await roleManager.RoleExistsAsync("Driver"))
        {
            await roleManager.CreateAsync(new IdentityRole<Guid>("Driver"));
        }

        if (!await roleManager.RoleExistsAsync("Dispatcher"))
        {
            await roleManager.CreateAsync(new IdentityRole<Guid>("Dispatcher"));
        }

        if (!await roleManager.RoleExistsAsync("EmsOperator"))
        {
            await roleManager.CreateAsync(new IdentityRole<Guid>("EmsOperator"));
        }
    }
}
