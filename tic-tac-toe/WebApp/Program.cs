using DAL;
using Helpers;
using Microsoft.EntityFrameworkCore;

// ========================= SET UP APP CONFIGURATION =========================
var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
                       throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

connectionString = connectionString.Replace("<%location%>", FileHelper.PathDb);

// ========================= CREATE DB when ASKED =========================
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

// ========================= SWITCH between JSON & DB system =========================
if (UseDatabase())
{
    builder.Services.AddScoped<IConfigRepo, ConfigRepoDb>();
    builder.Services.AddScoped<IGameRepo, GameRepoDb>();
}
else
{
    builder.Services.AddScoped<IConfigRepo, ConfigRepoJson>();
    builder.Services.AddScoped<IGameRepo, GameRepoJson>();
}


builder.Services.AddDatabaseDeveloperPageExceptionFilter();
builder.Services.AddRazorPages();


var app = builder.Build();

// Configure the HTTP request pipeline.


if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}


app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
    .WithStaticAssets();

app.Run();
return;


bool UseDatabase()
{
    return true;
}