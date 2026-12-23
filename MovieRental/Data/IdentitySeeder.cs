using Microsoft.AspNetCore.Identity;
using MovieRental.Models;

namespace MovieRental.Data;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        // Les services Identity sont scoped : il faut créer une portée au démarrage.
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;
        var roleManager = provider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = provider.GetRequiredService<UserManager<ApplicationUser>>();
        var configuration = provider.GetRequiredService<IConfiguration>();
        var logger = provider.GetRequiredService<ILoggerFactory>().CreateLogger("IdentitySeeder");

        foreach (var role in new[] { Roles.Admin, Roles.Customer })
        {
            if (!await roleManager.RoleExistsAsync(role))
                Check(await roleManager.CreateAsync(new IdentityRole(role)));
        }

        var email = configuration["AdminAccount:Email"];
        // Lu depuis les User Secrets (dev) ou la variable AdminAccount__Password.
        var password = configuration["AdminAccount:Password"];

        if (string.IsNullOrWhiteSpace(email))
            return;

        var admin = await userManager.FindByEmailAsync(email);
        if (admin is null)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                logger.LogWarning("AdminAccount:Password absent : compte administrateur non créé.");
                return;
            }

            admin = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true };
            Check(await userManager.CreateAsync(admin, password));
        }

        if (!await userManager.IsInRoleAsync(admin, Roles.Admin))
            Check(await userManager.AddToRoleAsync(admin, Roles.Admin));
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(
                string.Join("; ", result.Errors.Select(e => e.Description)));
    }
}
