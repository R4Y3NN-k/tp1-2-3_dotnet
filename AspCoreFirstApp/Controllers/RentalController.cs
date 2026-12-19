using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Controllers
{
    // Partie avancée 1 : un contrôleur qui travaille avec DEUX DbContext (deux bases).
    public class RentalController : Controller
    {
        private readonly ApplicationDbContext _catalog;   // CinemaDb : Movies (IsAvailable)
        private readonly RentalDbContext _rentals;        // RentalDb : Customers, Rentals

        public RentalController(ApplicationDbContext catalog, RentalDbContext rentals)
        {
            _catalog = catalog;
            _rentals = rentals;
        }

        // GET /Rental
        public async Task<IActionResult> Index()
        {
            // Include(r => r.Customer) fonctionne : même contexte, même base (JOIN SQL).
            var rentals = await _rentals.Rentals
                .AsNoTracking()
                .Include(r => r.Customer)
                .OrderByDescending(r => r.RentedAt)
                .ToListAsync();

            // Include vers Movie est impossible (autre contexte, autre base).
            // On fait une seconde requête puis la « jointure » en mémoire.
            var movieIds = rentals.Select(r => r.MovieId).Distinct().ToList();
            var movieNames = await _catalog.Movies
                .AsNoTracking()
                .Where(m => movieIds.Contains(m.Id))
                .ToDictionaryAsync(m => m.Id, m => m.Name);

            var rows = rentals
                .Select(r => new RentalRow(
                    r.Id,
                    r.MovieId,
                    movieNames.GetValueOrDefault(r.MovieId, $"(film #{r.MovieId} introuvable)"),
                    r.Customer?.Name ?? "?",
                    r.RentedAt))
                .ToList();

            return View(rows);
        }

        // GET /Rental/Create
        public async Task<IActionResult> Create()
        {
            await PopulateListsAsync();
            return View(new RentalCreateViewModel());
        }

        // POST /Rental/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RentalCreateViewModel input)
        {
            var movie = await _catalog.Movies.FirstOrDefaultAsync(m => m.Id == input.MovieId);
            if (input.MovieId > 0 && (movie is null || !movie.IsAvailable))
            {
                ModelState.AddModelError(nameof(input.MovieId), "Ce film n'est pas disponible.");
            }
            if (input.CustomerId > 0 && !await _rentals.Customers.AnyAsync(c => c.Id == input.CustomerId))
            {
                ModelState.AddModelError(nameof(input.CustomerId), "Ce client n'existe pas.");
            }
            if (!ModelState.IsValid || movie is null)
            {
                await PopulateListsAsync();
                return View(input);
            }

            // SaveChanges est transactionnel À L'INTÉRIEUR d'un contexte seulement.
            // Ici : deux contextes = deux connexions = deux transactions indépendantes.
            var rental = new Rental
            {
                MovieId = movie.Id,
                CustomerId = input.CustomerId,
                RentedAt = DateTime.UtcNow
            };
            _rentals.Rentals.Add(rental);
            await _rentals.SaveChangesAsync();          // transaction n°1 -> RentalDb (validée)

            movie.IsAvailable = false;
            try
            {
                await _catalog.SaveChangesAsync();      // transaction n°2 -> CinemaDb
            }
            catch
            {
                // La transaction n°1 est déjà validée : pas de rollback automatique possible.
                // On compense à la main pour ne pas laisser une location « orpheline ».
                _rentals.Rentals.Remove(rental);
                await _rentals.SaveChangesAsync();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // POST /Rental/Return/5 : retour du film (suppression de la location + film de nouveau disponible)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(int id)
        {
            var rental = await _rentals.Rentals.FindAsync(id);
            if (rental is null)
            {
                return NotFound();
            }

            _rentals.Rentals.Remove(rental);
            await _rentals.SaveChangesAsync();          // RentalDb

            var movie = await _catalog.Movies.FindAsync(rental.MovieId);
            if (movie is not null)
            {
                movie.IsAvailable = true;
                await _catalog.SaveChangesAsync();      // CinemaDb (transaction séparée)
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateListsAsync()
        {
            var movies = await _catalog.Movies.AsNoTracking()
                .Where(m => m.IsAvailable)
                .OrderBy(m => m.Name)
                .ToListAsync();
            var customers = await _rentals.Customers.AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();

            ViewBag.Movies = new SelectList(movies, nameof(Movie.Id), nameof(Movie.Name));
            ViewBag.Customers = new SelectList(customers, nameof(Customer.Id), nameof(Customer.Name));
        }
    }
}
