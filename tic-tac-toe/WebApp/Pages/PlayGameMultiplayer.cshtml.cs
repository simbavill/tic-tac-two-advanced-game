using ConsoleApp;
using DAL;
using Domain;
using GameBrain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages;

public class PlayGameMultiplayer : PageModel
{
    public PlayGameMultiplayer(IConfigRepo configRepo, IGameRepo gameRepo)
    {
        _gameRepo = gameRepo;
    }

    private readonly IGameRepo _gameRepo;

    [BindProperty(SupportsGet = true)] public string? Error { get; set; }
    [BindProperty(SupportsGet = true)] public string UserName { get; set; } = null!;
    [BindProperty(SupportsGet = true)] public string? SecondUserName { get; set; }
    [BindProperty(SupportsGet = true)] public Guid GameId { get; set; }

    public bool? RemovePiece { get; set; } = null!;
    public Game Game { get; set; } = null!;
    public TicTacToeBrain GameInstance { get; set; } = null!;


    public IActionResult OnGet(int? x, int? y, bool? moveGrid, bool? removePiece = false, bool? isMultiplayer = false, string? secondUserName = null)
    {
        var returnPage =
            WebController.MainGameLoop(_gameRepo, GameId, UserName, SecondUserName, isMultiplayer, x, y, moveGrid, removePiece);

        Game = WebController.GetGame();
        GameInstance = WebController.GetGameInstance();

        if (returnPage) return Page();

        return RedirectToPage("./ShowCompletedGame", new { UserName, SecondUserName, GameId });
    }
}