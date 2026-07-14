using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RealEstateApp.Infrastructure.Identity.Entities;

namespace RealEstateApp.Infrastructure.Identity.Seeds
{
    public static class DefaultDeveloperUser
    {
        public static async Task SeedAsync(UserManager<AppUser> userManager)
        {

            var developerUser = new AppUser
            {
                Id = Guid.NewGuid().ToString(),
                UserName = "developer",
                Email = "developer@realestateapp.com",
                EmailConfirmed = true,
                Nombre = "Joshua",
                Apellido = "Abreu",
                EstaActivo = true
            };

            if (!await userManager.Users.AnyAsync(u => u.UserName == developerUser.UserName))
            {
                await userManager.CreateAsync(developerUser, "DevJoshua123*");
                await userManager.AddToRoleAsync(developerUser, "Desarrollador");
            }

        }
    }
}
