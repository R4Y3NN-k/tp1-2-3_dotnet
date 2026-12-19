using AspCoreFirstApp.Data;
using AspCoreFirstApp.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AspCoreFirstApp.Controllers
{
    // Contrôleur volontairement laissé en routage conventionnel
    // (route "default" : {controller=Home}/{action=Index}/{id?}).
    public class MovieCustomerController : Controller
    {
        // Q5 : GET /MovieCustomer/Index/1  => film n°1 + les clients qui l'ont réservé
        public IActionResult Index(int id = 1)
        {
            var movie = StaticData.Movies.FirstOrDefault(m => m.Id == id);
            if (movie == null)
            {
                return NotFound();
            }

            var viewModel = new MovieCustomerViewModel
            {
                Movie = movie,
                Customers = StaticData.Customers
                    .Where(c => c.ReservedMovieIds.Contains(movie.Id))
                    .ToList()
            };

            return View(viewModel);
        }

        // Q6 : GET /MovieCustomer/CustomerDetails/2
        public IActionResult CustomerDetails(int id)
        {
            var customer = StaticData.Customers.FirstOrDefault(c => c.Id == id);
            if (customer == null)
            {
                return Content("Client introuvable");
            }
            return Content(customer.Name ?? string.Empty);
        }
    }
}
