using Todo.Interfaces;
using Todo.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSession();//injection des dépendance(déclare au framework que ton application va utiliser le mécanisme de Session)


//injection de dépendance donne la possibilité au classe X  de traivailler avec une classe Y sans l'instancier 
builder.Services.AddScoped<IsessionManager, SessionManager>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseSession();//configuration middleWare
// cherche si dans la requete, il existe une cookie , dan la session 
//si Oui : il récupere la cookie
//sinon il crée une nouvelle Session 
app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();






app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Todo}/{action=Add}/{id?}")
    .WithStaticAssets();


app.Run();
