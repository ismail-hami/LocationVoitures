using LocationVoitures.Data;
using Microsoft.AspNetCore.Identity;

namespace LocationVoitures.Web;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration config)
    {
        var roles = services.GetRequiredService<RoleManager<IdentityRole<int>>>();
        foreach (var name in new[] { "Client", "Agent", "Admin" })
            if (!await roles.RoleExistsAsync(name))
                await roles.CreateAsync(new IdentityRole<int>(name));

        var users = services.GetRequiredService<UserManager<Utilisateur>>();
        const string email = "admin@location.ma";
        var password = config["Admin:Password"];

        if (password is null || await users.FindByEmailAsync(email) is not null) return;

        var admin = new Administrateur { UserName = email, Email = email, Nom = "Admin" };
        if ((await users.CreateAsync(admin, password)).Succeeded)
            await users.AddToRoleAsync(admin, "Admin");
    }
}