using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Controllers
{
    // TP1 Q4 : routage par attributs ([controller] => "Movie").
    // TP2 : les films sont lus/écrits en base via le ApplicationDbContext injecté.
    [Route("[controller]")]
    public class MovieController : Controller
    {
        private const int DefaultPageSize = 5;
        private static readonly string[] SortKeys =
            { "id", "id_desc", "name", "name_desc", "genre", "genre_desc" };

        private readonly ApplicationDbContext _db;

        public MovieController(ApplicationDbContext db) => _db = db;

        // GET /Movie?sortOrder=genre_desc&page=2&pageSize=5
        // « C'est à vous » 2 et 3 : liste avec le genre (Include), tri dynamique et pagination.
        [HttpGet("")]
        [HttpGet("Index")]
        public async Task<IActionResult> Index(string? sortOrder, int page = 1, int pageSize = DefaultPageSize)
        {
            sortOrder = SortKeys.Contains(sortOrder) ? sortOrder : "name";
            pageSize = Math.Clamp(pageSize, 1, 50);

            // Pour chaque colonne : un clic trie en ascendant, un second clic en descendant.
            ViewData["CurrentSort"] = sortOrder;
            ViewData["IdSort"] = sortOrder == "id" ? "id_desc" : "id";
            ViewData["NameSort"] = sortOrder == "name" ? "name_desc" : "name";
            ViewData["GenreSort"] = sortOrder == "genre" ? "genre_desc" : "genre";

            // AsNoTracking : lecture seule, EF ne garde pas les entités dans le change tracker.
            // Include : jointure (INNER JOIN Genres) pour charger m.Genre dans la même requête.
            IQueryable<Movie> query = _db.Movies.AsNoTracking().Include(m => m.Genre);

            // Rien n'est encore envoyé à la base : on compose un IQueryable,
            // traduit en ORDER BY ... OFFSET/FETCH par PaginatedList.CreateAsync.
            query = sortOrder switch
            {
                "id" => query.OrderBy(m => m.Id),
                "id_desc" => query.OrderByDescending(m => m.Id),
                "name_desc" => query.OrderByDescending(m => m.Name).ThenBy(m => m.Id),
                "genre" => query.OrderBy(m => m.Genre!.Name).ThenBy(m => m.Name).ThenBy(m => m.Id),
                "genre_desc" => query.OrderByDescending(m => m.Genre!.Name).ThenBy(m => m.Name).ThenBy(m => m.Id),
                _ => query.OrderBy(m => m.Name).ThenBy(m => m.Id),
            };

            return View(await PaginatedList<Movie>.CreateAsync(query, page, pageSize));
        }

        // GET /Movie/Details/1
        [HttpGet("Details/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var movie = await _db.Movies
                .AsNoTracking()
                .Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);

            return movie is null ? NotFound() : View(movie);
        }

        // GET /Movie/Create
        [HttpGet("Create")]
        public async Task<IActionResult> Create()
        {
            await PopulateGenresAsync();
            return View();
        }

        // POST /Movie/Create
        // [Bind] : seuls Name et GenreId sont acceptés (protection contre le sur-postage).
        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie movie)
        {
            await ValidateGenreAsync(movie.GenreId);
            if (!ModelState.IsValid)
            {
                await PopulateGenresAsync(movie.GenreId);
                return View(movie);
            }

            _db.Movies.Add(movie);           // état Added
            await _db.SaveChangesAsync();    // INSERT INTO [Movies] ... OUTPUT INSERTED.[Id]
            return RedirectToAction(nameof(Index));
        }

        // GET /Movie/Edit/1
        [HttpGet("Edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _db.Movies.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
            if (movie is null)
            {
                return NotFound();
            }

            await PopulateGenresAsync(movie.GenreId);
            return View(movie);
        }

        // POST /Movie/Edit/1
        // On recharge l'entité suivie puis TryUpdateModelAsync ne copie QUE Name et GenreId.
        // Avantages : IsAvailable n'est pas écrasé par une valeur par défaut, et EF n'envoie
        // un UPDATE que pour les colonnes réellement modifiées (rien du tout si aucun changement).
        [HttpPost("Edit/{id:int}")]
        [ActionName("Edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPost(int id)
        {
            var movieToUpdate = await _db.Movies.FirstOrDefaultAsync(m => m.Id == id);
            if (movieToUpdate is null)
            {
                return NotFound();
            }

            if (await TryUpdateModelAsync(movieToUpdate, "", m => m.Name, m => m.GenreId))
            {
                await ValidateGenreAsync(movieToUpdate.GenreId);
                if (ModelState.IsValid)
                {
                    try
                    {
                        await _db.SaveChangesAsync();
                        return RedirectToAction(nameof(Index));
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        // Le film a été supprimé entre-temps (l'UPDATE n'a touché aucune ligne).
                        if (!await _db.Movies.AnyAsync(m => m.Id == id))
                        {
                            return NotFound();
                        }
                        throw;
                    }
                }
            }

            await PopulateGenresAsync(movieToUpdate.GenreId);
            return View(movieToUpdate);
        }

        // GET /Movie/Delete/1 : page de confirmation
        [HttpGet("Delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _db.Movies
                .AsNoTracking()
                .Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);

            return movie is null ? NotFound() : View(movie);
        }

        // POST /Movie/Delete/1 : suppression effective
        [HttpPost("Delete/{id:int}")]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _db.Movies.FindAsync(id);
            if (movie is not null)
            {
                // Les locations sont dans une AUTRE base : aucune clé étrangère ne protège
                // Rental.MovieId. On refuse donc nous-mêmes de supprimer un film loué.
                if (!movie.IsAvailable)
                {
                    TempData["Error"] = "Ce film est actuellement loué : enregistrez son retour avant de le supprimer.";
                    return RedirectToAction(nameof(Delete), new { id });
                }

                _db.Movies.Remove(movie);        // état Deleted
                await _db.SaveChangesAsync();    // DELETE FROM [Movies] WHERE [Id] = @p0
            }

            return RedirectToAction(nameof(Index));
        }

        // TP1 Q1 à Q3 : GET /Movie/released/2020/03   ou   GET /Movie/released/2020
        [HttpGet("released/{year:int:length(4)}/{month:int:range(1,12)?}")]
        public IActionResult ByRelease(int year, int? month)
        {
            return month.HasValue
                ? Content($"Films sortis en {month:D2}/{year}")
                : Content($"Films sortis en {year} (tous les mois)");
        }

        // Liste déroulante des genres (asp-items="ViewBag.Genres" dans les vues).
        private async Task PopulateGenresAsync(object? selectedGenreId = null)
        {
            var genres = await _db.Genres.AsNoTracking().OrderBy(g => g.Name).ToListAsync();
            ViewBag.Genres = new SelectList(genres, nameof(Genre.Id), nameof(Genre.Name), selectedGenreId);
        }

        // Un GenreId inexistant ferait échouer la clé étrangère (DbUpdateException) :
        // on le transforme en erreur de validation lisible.
        private async Task ValidateGenreAsync(int genreId)
        {
            if (genreId > 0 && !await _db.Genres.AnyAsync(g => g.Id == genreId))
            {
                ModelState.AddModelError(nameof(Movie.GenreId), "Ce genre n'existe pas.");
            }
        }
    }
}
