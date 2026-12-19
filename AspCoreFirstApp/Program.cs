var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

// Routage conventionnel : règle globale suivie par HomeController et MovieCustomerController.
//
// Q1 à Q3 (version conventionnelle, remplacée en Q4 par les attributs de MovieController) :
// app.MapControllerRoute(
//     name: "MovieByRelease",
//     pattern: "Movie/released/{year:int:length(4)}/{month:int:range(1,12)?}",
//     defaults: new { controller = "Movie", action = "ByRelease" });
// Elle doit être déclarée AVANT la route "default". Une action routée par attributs
// n'est plus jamais atteinte par une route conventionnelle.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Routage par attributs ([Route], [HttpGet]...) utilisé par MovieController.
// Testé : pas indispensable ici, car MapControllerRoute enregistre déjà la source
// d'endpoints MVC qui contient aussi les routes par attributs. Indispensable en revanche
// dans une application sans route conventionnelle (ex. une Web API).
// On le garde pour rendre l'intention explicite ; il ne crée pas de doublons.
app.MapControllers();


app.Run();
