using DAL;
using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace WebApp.Pages
{
    public class LoadGames : PageModel
    {
        private readonly AppDbContext _ctx;
        private readonly IGameRepo _gameRepo;

        public LoadGames(AppDbContext ctx, IGameRepo gameRepo)
        {
            _ctx = ctx;
            _gameRepo = gameRepo;
        }

        [BindProperty(SupportsGet = true)] public string UserName { get; set; } = null!;
        [BindProperty(SupportsGet = true)] public string? SecondUserName { get; set; }
        
        public IList<Game> Game { get; set; } = null!;

        public Task OnGet()
        {
            var isMultiplayer = true;
            Game = _gameRepo.GetGames(UserName, isMultiplayer);
            
            return Task.CompletedTask;
        }
    }
}