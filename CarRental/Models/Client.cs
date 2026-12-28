
using System.ComponentModel.DataAnnotations;

namespace CarRental.Models
{
    public class Client
    {
        public int Id { get; set; }

        [Required]
        public string Nom { get; set; } = "";

        [Required]
        public string Prenom { get; set; } = "";

        public string Telephone { get; set; } = "";

        [EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        public string CIN { get; set; } = "";
    }
}
