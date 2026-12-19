namespace AspCoreFirstApp.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string? Name { get; set; }

        // Identifiants des films réservés par ce client
        public List<int> ReservedMovieIds { get; set; } = new();
    }
}
