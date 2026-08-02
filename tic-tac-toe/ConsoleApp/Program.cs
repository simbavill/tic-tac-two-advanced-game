using ConsoleApp;
using DAL;
using IH = Helpers.InputHelpers;
using SH = Helpers.StringHelpers;
using FH = Helpers.FileHelper;
using Microsoft.EntityFrameworkCore;

var connectionString = $"Data Source={FH.PathDb}app.db";
var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
optionsBuilder.UseSqlite(connectionString);
using var db = new AppDbContext(optionsBuilder.Options);

// ========================= LOGIN / Username =========================
var loginUsername = IH.PromptAndValidateInput<string>(SH.PromptUsername, "Guest", IH.LengthReq32);

// ========================= SET UP / SWITCH between JSON & DB system =========================
if (UseDatabase())
{
    var configRepo = new ConfigRepoDb(db);
    var gameRepo = new GameRepoDb(db);
    Menus.Init(configRepo, gameRepo, loginUsername);
}
else
{
    var configRepo = new ConfigRepoJson();
    var gameRepo = new GameRepoJson();
    Menus.Init(configRepo, gameRepo, loginUsername);
}

// ========================= RUN THE GAME =========================

Menus.MainMenu.Run();
return;


bool UseDatabase()
{
    
    return true;
}