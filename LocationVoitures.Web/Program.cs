using LocationVoitures.Data;
using LocationVoitures.Services;
using LocationVoitures.Services.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddIdentity<Utilisateur, IdentityRole<int>>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddScoped<CategorieService>();
builder.Services.AddScoped<VehiculeService>();
builder.Services.AddHttpClient<CatalogueVehiculeService>(c =>
{
    c.Timeout = TimeSpan.FromSeconds(10);
    c.DefaultRequestHeaders.UserAgent.ParseAdd("LocationVoitures/1.0 (projet etudiant)");
});
builder.Services.AddScoped<RechercheService>();
builder.Services.AddScoped<ReservationService>();
builder.Services.AddScoped<DocumentService>();
builder.Services.AddScoped<EtatLieuxService>();
builder.Services.AddScoped<TarifService>();
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();   // creates the database and tables
    await LocationVoitures.Web.SeedData.InitializeAsync(scope.ServiceProvider, app.Configuration);
}
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();