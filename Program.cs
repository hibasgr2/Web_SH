using Web_SH.Data;
using Web_SH.Repos;
using Web_SH.services;
using Web_SH.Services;
using Microsoft.EntityFrameworkCore;


//Partie Injection des dependances
var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddScoped<ClientsRepos>();
builder.Services.AddScoped<ClientService>();

builder.Services.AddScoped<LivreurRepos>();
builder.Services.AddScoped<LivreurService>();

builder.Services.AddScoped<ProduitRepos>();
builder.Services.AddScoped<ProduitService>();

builder.Services.AddScoped<CategoryRepos>();
builder.Services.AddScoped<CategoryService>();

builder.Services.AddScoped<PanierRepos>();
builder.Services.AddScoped<PanierService>();

builder.Services.AddScoped<CommandeRepos>();
builder.Services.AddScoped<CommandeService>();

builder.Services.AddSession();

builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("connexionDatabase");
builder.Services.AddDbContext<MyDBContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = "ClientCookie";
    options.DefaultSignInScheme = "ClientCookie";
    options.DefaultChallengeScheme = "ClientCookie";
})
.AddCookie("ClientCookie", options =>
{
    options.LoginPath = "/Client/SignIn";
    options.AccessDeniedPath = "/Client/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(2);
})
.AddCookie("LivreurCookie", options =>
{
    options.LoginPath = "/Livreur/SignIn";
    options.AccessDeniedPath = "/Livreur/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(2);
});



builder.Services.AddAuthorization();


//Partie Middleware

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();
app.UseSession();



app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
