using AspCoreFirstApp.Data;
using AspCoreFirstApp.Data.Seed;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Repositories;
using AspCoreFirstApp.Services;
using DotNetEnv;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using MySqlServerVersion = Microsoft.EntityFrameworkCore.ServerVersion;

Env.Load();

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")?
    .Replace("${DB_PASSWORD}", builder.Configuration["DB_PASSWORD"], StringComparison.Ordinal)
    ?? throw new InvalidOperationException("La chaîne de connexion DefaultConnection est introuvable.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, MySqlServerVersion.AutoDetect(connectionString)));

var rentalConnectionString = builder.Configuration
    .GetConnectionString("DefaultConnection2")?
    .Replace("${DB_PASSWORD}", builder.Configuration["DB_PASSWORD"], StringComparison.Ordinal)
    ?? throw new InvalidOperationException("La chaîne de connexion DefaultConnection2 est introuvable.");

builder.Services.AddDbContext<RentalDbContext>(options =>
    options.UseMySql(rentalConnectionString, MySqlServerVersion.AutoDetect(rentalConnectionString)));

var identityConnectionString = builder.Configuration
    .GetConnectionString("IdentityConnection")?
    .Replace("${DB_PASSWORD}", builder.Configuration["DB_PASSWORD"], StringComparison.Ordinal)
    ?? connectionString;

builder.Services.AddDbContext<AppIdentityDbContext>(options =>
    options.UseMySql(identityConnectionString, MySqlServerVersion.AutoDetect(identityConnectionString)));

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppIdentityDbContext>();

builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
});

builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection(MongoDbSettings.SectionName));
builder.Services.AddSingleton<IMongoClient>(_ =>
{
    var mongoSettings = MongoClientSettings.FromConnectionString(
        builder.Configuration["MongoDb:ConnectionString"]!);
    mongoSettings.ServerSelectionTimeout = TimeSpan.FromSeconds(10);
    return new MongoClient(mongoSettings);
});

builder.Services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));
builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();

builder.Services.AddScoped<IMovieService, MovieService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IGenreService, GenreService>();
builder.Services.AddScoped<IRentalService, RentalService>();
builder.Services.AddScoped<ReviewService>();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.AddScoped<ICustomerAccountService, CustomerAccountService>();
var app = builder.Build();
await IdentitySeeder.SeedRolesAndAdminAsync(app.Services);
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapRazorPages();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllers();

app.Run();