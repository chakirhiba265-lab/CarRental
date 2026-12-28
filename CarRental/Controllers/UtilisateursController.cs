
using CarRental.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CarRental.Controllers
{
    [Authorize(Roles = "ADMIN")]
    public class UtilisateursController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UtilisateursController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // Afficher tous les utilisateurs
        public async Task<IActionResult> Index()
        {
            var utilisateurs = _userManager.Users.ToList();
            var liste = new List<UtilisateurViewModel>();

            foreach (var utilisateur in utilisateurs)
            {
                var roles = await _userManager.GetRolesAsync(utilisateur);

                liste.Add(new UtilisateurViewModel
                {
                    Id = utilisateur.Id,
                    Nom = utilisateur.Nom,
                    Prenom = utilisateur.Prenom,
                    Email = utilisateur.Email ?? "",
                    Role = roles.FirstOrDefault() ?? "Aucun rôle"
                });
            }

            return View(liste);
        }

        // Afficher le formulaire de modification du rôle
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var utilisateur = await _userManager.FindByIdAsync(id);

            if (utilisateur == null)
                return NotFound();

            var roles = await _userManager.GetRolesAsync(utilisateur);

            var model = new UtilisateurViewModel
            {
                Id = utilisateur.Id,
                Nom = utilisateur.Nom,
                Prenom = utilisateur.Prenom,
                Email = utilisateur.Email ?? "",
                Role = roles.FirstOrDefault() ?? "CLIENT"
            };

            ViewBag.Roles = new SelectList(
                _roleManager.Roles.ToList(),
                "Name",
                "Name",
                model.Role);

            return View(model);
        }

        // Enregistrer le nouveau rôle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UtilisateurViewModel model)
        {
            var utilisateur = await _userManager.FindByIdAsync(model.Id);

            if (utilisateur == null)
                return NotFound();

            var roleExiste = await _roleManager.RoleExistsAsync(model.Role);

            if (!roleExiste)
            {
                ModelState.AddModelError("Role", "Ce rôle n'existe pas.");

                ViewBag.Roles = new SelectList(
                    _roleManager.Roles.ToList(),
                    "Name",
                    "Name",
                    model.Role);

                return View(model);
            }

            // Empêcher l'administrateur de retirer son propre rôle
            if (utilisateur.Id == _userManager.GetUserId(User)
                && model.Role != "ADMIN")
            {
                ModelState.AddModelError(
                    "Role",
                    "Vous ne pouvez pas retirer votre propre rôle ADMIN.");

                ViewBag.Roles = new SelectList(
                    _roleManager.Roles.ToList(),
                    "Name",
                    "Name",
                    model.Role);

                return View(model);
            }

            var anciensRoles = await _userManager.GetRolesAsync(utilisateur);

            var resultatSuppression =
                await _userManager.RemoveFromRolesAsync(utilisateur, anciensRoles);

            if (!resultatSuppression.Succeeded)
            {
                ModelState.AddModelError("", "Impossible de modifier les anciens rôles.");

                ViewBag.Roles = new SelectList(
                    _roleManager.Roles.ToList(),
                    "Name",
                    "Name",
                    model.Role);

                return View(model);
            }

            var resultatAjout =
                await _userManager.AddToRoleAsync(utilisateur, model.Role);

            if (!resultatAjout.Succeeded)
            {
                ModelState.AddModelError("", "Impossible d'attribuer le nouveau rôle.");

                ViewBag.Roles = new SelectList(
                    _roleManager.Roles.ToList(),
                    "Name",
                    "Name",
                    model.Role);

                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
