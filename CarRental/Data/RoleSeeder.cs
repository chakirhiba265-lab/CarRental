
using CarRental.Models;
using Microsoft.AspNetCore.Identity;

namespace CarRental.Data
{
    public static class RoleSeeder
    {
        public static async Task InitializeAsync(
            IServiceProvider serviceProvider)
        {
            var roleManager =
                serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            var userManager =
                serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            var configuration =
                serviceProvider.GetRequiredService<IConfiguration>();

            // Créer les rôles
            string[] roles = { "ADMIN", "AGENT", "CLIENT" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Récupérer les informations du premier administrateur
            var email = configuration["Admin:Email"];
            var password = configuration["Admin:Password"];

            if (string.IsNullOrWhiteSpace(email))
                return;

            var admin = await userManager.FindByEmailAsync(email);

            // Créer le compte s'il n'existe pas
            if (admin == null)
            {
                if (string.IsNullOrWhiteSpace(password))
                    throw new InvalidOperationException(
                        "Le mot de passe ADMIN est manquant dans la configuration.");

                admin = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    Nom = "Administrateur",
                    Prenom = "Principal",
                    EmailConfirmed = true
                };

                var resultat = await userManager.CreateAsync(admin, password);

                if (!resultat.Succeeded)
                {
                    var erreurs = string.Join(
                        ", ",
                        resultat.Errors.Select(e => e.Description));

                    throw new InvalidOperationException(
                        "Création ADMIN impossible : " + erreurs);
                }
            }

            // Attribuer le rôle ADMIN
            if (!await userManager.IsInRoleAsync(admin, "ADMIN"))
            {
                await userManager.AddToRoleAsync(admin, "ADMIN");
            }
        }
    }
}
