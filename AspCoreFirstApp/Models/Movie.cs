using System.ComponentModel.DataAnnotations;

namespace AspCoreFirstApp.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom du film est obligatoire.")]
        [Display(Name = "Nom")]
        public string Name { get; set; } = string.Empty;

        // « C'est à vous » 1 : relation Genre (1) — (N) Movie.
        // GenreId = clé étrangère, Genre = propriété de navigation (chargée avec Include).
        [Display(Name = "Genre")]
        [Required(ErrorMessage = "Veuillez choisir un genre.")]
        [Range(1, int.MaxValue, ErrorMessage = "Veuillez choisir un genre.")]
        public int GenreId { get; set; }

        public Genre? Genre { get; set; }

        // Partie avancée 1 : disponibilité à la location (migration AddIsAvailableToMovie).
        [Display(Name = "Disponible")]
        public bool IsAvailable { get; set; } = true;
    }
}
