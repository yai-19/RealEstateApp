using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RealEstateApp.Infrastructure.Identity.Entities;


namespace RealEstateApp.Infrastructure.Identity.Seeds
{
    public static class DefaultAdminUser
    {
        public static async Task SeedAsync(UserManager<AppUser> userManager)
        {
            AppUser user = new()
            {
                Id = Guid.NewGuid().ToString(),
                UserName = "admin",
                Email = "admin@realestateapp.com",
                EmailConfirmed = true,
                Nombre = "Perla",
                Apellido = "Matos",
                EstaActivo = true
            };

            if (!await userManager.Users.AnyAsync(u => u.UserName == user.UserName))
            {
                await userManager.CreateAsync(user, "AdminPerla123*");
                await userManager.AddToRoleAsync(user, "Administrador");
            }

        }
    }
}
