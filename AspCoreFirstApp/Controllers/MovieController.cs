using AspCoreFirstApp.Data;
using Microsoft.AspNetCore.Mvc;

namespace AspCoreFirstApp.Controllers
{
    // Q4 : routage par attributs.
    // [controller] est remplacé par le nom du contrôleur sans le suffixe => "Movie".
    // Les actions d'un contrôleur routé par attributs ne sont plus accessibles
    // via les routes conventionnelles déclarées dans Program.cs.
    [Route("[controller]")]
    public class MovieController : Controller
    {
        // GET /Movie   et   GET /Movie/Index
        [HttpGet("")]
        [HttpGet("Index")]
        public IActionResult Index()
        {
            return View(StaticData.Movies);
        }

        // GET /Movie/Details/1   (Q7 : page de détails)
        [HttpGet("Details/{id:int}")]
        public IActionResult Details(int id)
        {
            var movie = StaticData.Movies.FirstOrDefault(m => m.Id == id);
            if (movie == null)
            {
                return NotFound();
            }
            return View(movie);
        }

        // GET /Movie/Edit/1
        [HttpGet("Edit/{id:int}")]
        public IActionResult Edit(int id)
        {
            return Content("Test Id " + id);
        }

        // Q1 à Q3 : GET /Movie/released/2020/03   ou   GET /Movie/released/2020
        // year  : entier de 4 chiffres
        // month : entier entre 1 et 12, optionnel (le "?" + le type nullable int?)
        [HttpGet("released/{year:int:length(4)}/{month:int:range(1,12)?}")]
        public IActionResult ByRelease(int year, int? month)
        {
            return month.HasValue
                ? Content($"Films sortis en {month:D2}/{year}")
                : Content($"Films sortis en {year} (tous les mois)");
        }
    }
}
