using Microsoft.AspNetCore.Identity;
using AspNetApiProject.Models;
using AspNetApiProject.Data;

public static class UserSeeder // #note: WE HAVE CLASS HERE then functions inside.
{
    // #error : so for me to use services, send them as params
    // #error : then we call the services from main...
    public static async Task SeedUsersAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole<Guid>> roleManager, ApplicationDbContext? context = null)
    {
        // Ensure roles exist first
        await RoleSeeder.SeedRolesAsync(roleManager);

        // Seed Admin User
        await SeedUserWithRole(userManager, "admin@ems.com", "admin123", "System Administrator", "Admin", context, null);

        // Seed Dispatcher Users
        await SeedUserWithRole(userManager, "dispatcher1@ems.com", "dispatch123", "John Doe", "Dispatcher", context, null);
        await SeedUserWithRole(userManager, "dispatcher2@ems.com", "dispatch123", "Jane Smith", "Dispatcher", context, null);

        // Seed EMS Operator Users
        await SeedUserWithRole(userManager, "operator1@ems.com", "operator123", "Mike Johnson", "EmsOperator", context, null);
        await SeedUserWithRole(userManager, "operator2@ems.com", "operator123", "Sarah Wilson", "EmsOperator", context, null);

        // Seed Driver Users with EMS Base assignments (rotating through available bases)
        await SeedUserWithRole(userManager, "driver1@ems.com", "driver123", "Carlos Rodriguez", "Driver", context, 163); // North EMS Station
        await SeedUserWithRole(userManager, "driver2@ems.com", "driver123", "Maria Garcia", "Driver", context, 164); // South EMS Station
        await SeedUserWithRole(userManager, "driver3@ems.com", "driver123", "David Brown", "Driver", context, 165); // East EMS Station
        await SeedUserWithRole(userManager, "driver4@ems.com", "driver123", "Lisa Davis", "Driver", context, 163); // North EMS Station
        await SeedUserWithRole(userManager, "driver5@ems.com", "driver123", "Robert Miller", "Driver", context, 164); // South EMS Station


        // Newly added drivers for remaining EMS bases
        await SeedUserWithRole(userManager, "driver6@ems.com", "driver123", "Anthony Perez", "Driver", context, 166); // 166 Base - CHO Office, Barangay Sto. Niño
        await SeedUserWithRole(userManager, "driver7@ems.com", "driver123", "Emily Johnson", "Driver", context, 167); // 167 Base - Barangay Hall Kalumpang
        await SeedUserWithRole(userManager, "driver8@ems.com", "driver123", "Mark Thompson", "Driver", context, 169); // 169 Base - Pugad Lawin, Barangay Fortune

        // Optional: Add more drivers per base if needed
        await SeedUserWithRole(userManager, "driver9@ems.com", "driver123", "Olivia Martinez", "Driver", context, 166);
        await SeedUserWithRole(userManager, "driver10@ems.com", "driver123", "James Anderson", "Driver", context, 167);
        await SeedUserWithRole(userManager, "driver11@ems.com", "driver123", "Sophia Lee", "Driver", context, 169);


    }

    private static async Task SeedUserWithRole(UserManager<ApplicationUser> userManager, string email, string password, string fullName, string roleName, ApplicationDbContext? context, int? emsBaseId)
    {
        // Check if user already exists
        if (await userManager.FindByEmailAsync(email) == null)
        {
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = fullName,
                EmailConfirmed = true,
                EmsBaseId = emsBaseId // Assign EMS base to drivers
            };

            var result = await userManager.CreateAsync(user, password);

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, roleName);
                Console.WriteLine($"Seeded user: {email} with role: {roleName}");

                if (emsBaseId.HasValue && context != null)
                {
                    // Verify the EMS base exists
                    var emsBase = await context.EmsBases.FindAsync(emsBaseId.Value);
                    if (emsBase != null)
                    {
                        Console.WriteLine($"Assigned driver {email} to EMS Base: {emsBase.BaseName}");
                    }
                }
            }
            else
            {
                Console.WriteLine($"Failed to seed user {email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }
    }
}
