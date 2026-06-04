using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using SolaRain.Models;
using SolaRain.Services;
using QuestPDF.Infrastructure;

// QuestPDF Lisans Ayarı (Ücretsiz Community sürümü için)
QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Veritabanı bağlantı dizesini daha güvenli hale getiriyoruz (SQLite dosya yolu sorunlarını önlemek için)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=kullanicikayit.db";
if (connectionString.Contains("Data Source=") && !connectionString.Contains(":\\") && !connectionString.Contains("/"))
{
    var dbName = connectionString.Replace("Data Source=", "");
    var dbPath = Path.Combine(builder.Environment.ContentRootPath, dbName);
    connectionString = $"Data Source={dbPath}";
}

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";
    });

// --- Çevresel Veri Servisleri ---
builder.Services.AddHttpClient("NasaPower", client =>
{
    client.BaseAddress = new Uri("https://power.larc.nasa.gov/");
    client.Timeout = TimeSpan.FromSeconds(30);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

builder.Services.AddHttpClient("OpenMeteo", client =>
{
    client.BaseAddress = new Uri("https://climate-api.open-meteo.com/");
    client.Timeout = TimeSpan.FromSeconds(30);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

builder.Services.AddScoped<ISolarService, SolarService>();
builder.Services.AddScoped<IWeatherService, WeatherService>();
builder.Services.AddSingleton<ICarbonService, CarbonService>();
// --- / Çevresel Veri Servisleri ---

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

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.EnsureCreated();
}

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
