using System.ComponentModel.DataAnnotations;

namespace AspCoreFirstApp.Models
{
    public class Genre
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom du genre est obligatoire.")]
        [Display(Name = "Nom")]
        public string Name { get; set; } = string.Empty;

        // Un genre peut contenir plusieurs films.
        public ICollection<Movie> Movies { get; set; } = new List<Movie>();
    }
}
