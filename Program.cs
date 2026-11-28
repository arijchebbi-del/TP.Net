using AspCoreFirstApp.Data;
using AspCoreFirstApp.Services;
using DotNetEnv;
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

builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection(MongoDbSettings.SectionName));
builder.Services.AddSingleton<IMongoClient>(_ =>
{
    var mongoSettings = MongoClientSettings.FromConnectionString(
        builder.Configuration["MongoDb:ConnectionString"]!);
    mongoSettings.ServerSelectionTimeout = TimeSpan.FromSeconds(10);
    return new MongoClient(mongoSettings);
});
builder.Services.AddScoped<ReviewService>();
builder.Services.AddScoped<RentalService>();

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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllers();

app.Run();
