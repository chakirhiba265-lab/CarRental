
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace CarRental.Models
{
    public class Voiture
    {
        public int Id { get; set; }

        [Required]
        public string Marque { get; set; } = "";

        [Required]
        public string Modele { get; set; } = "";

        [Required]
        public string Immatriculation { get; set; } = "";

        public int Annee { get; set; }

        [Precision(10, 2)]
        public decimal PrixParJour { get; set; }

        public string Statut { get; set; } = "Disponible";
    }
}
