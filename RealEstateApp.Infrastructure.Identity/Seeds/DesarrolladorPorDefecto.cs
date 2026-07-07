using Microsoft.AspNetCore.Identity;
using RealEstateApp.Core.Application.Enums;
using RealEstateApp.Infrastructure.Identity.Entities;

namespace RealEstateApp.Infrastructure.Identity.Seeds
{
    public static class DesarrolladorPorDefecto
    {
        public static async Task SeedAsync(UserManager<UsuarioAplicacion> userManager, RoleManager<IdentityRole> roleManager)
        {
            UsuarioAplicacion defaultUser = new()
            {
                UserName = "developeruser",
                Email = "developer@realestateapp.com",
                Nombre = "Desarrollador",
                Apellido = "Usuario",
                EmailConfirmed = true,
                PhoneNumberConfirmed = true,
                EsActivo = true
            };

            if (userManager.Users.All(u => u.Id != defaultUser.Id))
            {
                var user = await userManager.FindByEmailAsync(defaultUser.Email);
                if (user == null)
                {
                    await userManager.CreateAsync(defaultUser, "123Pa$$word!");
                    await userManager.AddToRoleAsync(defaultUser, Roles.Desarrollador.ToString());
                }
            }
        }
    }
}
