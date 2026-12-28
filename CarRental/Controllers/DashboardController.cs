
using CarRental.Data;
using CarRental.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
namespace CarRental.Controllers
{
    [Authorize(Roles = "ADMIN")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var statistiques = new DashboardViewModel
            {
                TotalVoitures = await _context.Voitures.CountAsync(),

                VoituresDisponibles = await _context.Voitures
                    .CountAsync(v => v.Statut == "Disponible"),

                TotalClients = await _context.Clients.CountAsync(),

                TotalUtilisateurs = await _context.Users.CountAsync()
            };

            return View(statistiques);
        }
    }
}
