using System.ComponentModel.DataAnnotations;

namespace AspCoreFirstApp.Models
{
    // Entité gérée par RentalDbContext (base RentalDb, schéma "rental").
    public class Customer
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom du client est obligatoire.")]
        [Display(Name = "Nom")]
        public string Name { get; set; } = string.Empty;
    }
}
