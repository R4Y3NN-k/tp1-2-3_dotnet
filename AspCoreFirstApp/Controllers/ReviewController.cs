using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Services;
using AspCoreFirstApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace AspCoreFirstApp.Controllers
{
    // Partie avancée 2 : avis clients dans MongoDB, catalogue dans SQL Server.
    public class ReviewController : Controller
    {
        private readonly ApplicationDbContext _catalog;
        private readonly ReviewService _reviews;

        public ReviewController(ApplicationDbContext catalog, ReviewService reviews)
        {
            _catalog = catalog;
            _reviews = reviews;
        }

        // GET /Review/Index/3 : avis du film n°3
        public async Task<IActionResult> Index(int id)
        {
            var movie = await _catalog.Movies.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
            if (movie is null)
            {
                return NotFound();
            }

            var model = new MovieReviewsViewModel
            {
                Movie = movie,
                NewReview = new ReviewInput { MovieId = id }
            };
            await LoadReviewsAsync(model);
            return View(model);
        }

        // POST /Review/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind(Prefix = nameof(MovieReviewsViewModel.NewReview))] ReviewInput input)
        {
            var movie = await _catalog.Movies.AsNoTracking().FirstOrDefaultAsync(m => m.Id == input.MovieId);
            if (movie is null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                var model = new MovieReviewsViewModel { Movie = movie, NewReview = input };
                await LoadReviewsAsync(model);
                return View(nameof(Index), model);
            }

            var review = new MovieReview
            {
                MovieId = input.MovieId,
                Author = input.Author.Trim(),
                Rating = input.Rating,
                Comment = string.IsNullOrWhiteSpace(input.Comment) ? null : input.Comment.Trim(),
                Tags = (input.Tags ?? string.Empty)
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList(),
                CreatedAt = DateTime.UtcNow
            };

            try
            {
                await _reviews.CreateAsync(review);
            }
            catch (Exception ex) when (ex is TimeoutException or MongoException)
            {
                TempData["Error"] = MongoUnavailableMessage(ex);
            }

            return RedirectToAction(nameof(Index), new { id = input.MovieId });
        }

        private async Task LoadReviewsAsync(MovieReviewsViewModel model)
        {
            try
            {
                model.Reviews = await _reviews.GetByMovieAsync(model.Movie.Id);
            }
            catch (Exception ex) when (ex is TimeoutException or MongoException)
            {
                // Le catalogue (SQL Server) reste utilisable même si MongoDB est arrêté.
                model.MongoError = MongoUnavailableMessage(ex);
            }
        }

        private static string MongoUnavailableMessage(Exception ex) =>
            "MongoDB est injoignable (le serveur est-il démarré sur mongodb://localhost:27017 ?). "
            + $"Détail : {ex.GetType().Name}.";
    }
}
