using ConsoleApp;
using DAL;
using Domain;
using GameBrain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages;

public class ShowCompletedGame : PageModel
{
    public ShowCompletedGame(IConfigRepo configRepo, IGameRepo gameRepo)
    {
        _configRepo = configRepo;
        _gameRepo = gameRepo;
    }

    private readonly IConfigRepo _configRepo;
    private readonly IGameRepo _gameRepo;

    [BindProperty(SupportsGet = true)] public string UserName { get; set; } = null!;

    [BindProperty(SupportsGet = true)] public Guid GameId { get; set; }

    public Game Game { get; set; } = null!;

    public TicTacToeBrain GameInstance { get; set; } = null!;


    public IActionResult OnGet()
    {
        var game = _gameRepo.GetGameById(GameId, UserName);
        Game = game!;
        
        GameInstance = new TicTacToeBrain(Game.GetGameState().Config, true, Game.GameState);

        return Page();
    }
}