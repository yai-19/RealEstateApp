using Microsoft.AspNetCore.Identity;

namespace RealEstateApp.Infrastructure.Identity.Seeds
{
    public static class DefaultRoleSeed
    {
        public static async Task SeedAsync(RoleManager<IdentityRole> roleManager)
        {
            var roles = new[]
            {
            new IdentityRole { Name = "Administrador", NormalizedName = "ADMINISTRADOR" },
            new IdentityRole { Name = "Desarrollador", NormalizedName = "DESARROLLADOR" },
            new IdentityRole { Name = "Agente", NormalizedName = "AGENTE" },
            new IdentityRole { Name = "Cliente", NormalizedName = "CLIENTE" }
        };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role.Name!))
                {
                    await roleManager.CreateAsync(role);
                }
            }
        }
    }
}
