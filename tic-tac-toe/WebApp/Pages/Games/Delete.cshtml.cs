using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using DAL;
using Domain;

namespace WebApp.Pages_Games
{
    public class DeleteModel : PageModel
    {
        private readonly DAL.AppDbContext _context;
        private readonly IConfigRepo _configRepo;
        private readonly IGameRepo _gameRepo;

        public DeleteModel(DAL.AppDbContext context, IConfigRepo configRepo, IGameRepo gameRepo)
        {
            _context = context;
            _configRepo = configRepo;
            _gameRepo = gameRepo;
        }

        [BindProperty] public Game Game { get; set; } = default!;
        [BindProperty(SupportsGet = true)] public string UserName { get; set; } = null!;


        public Task<IActionResult> OnGetAsync(Guid? id)
        {
            if (id == null)
            {
                return Task.FromResult<IActionResult>(NotFound());
            }

            var game = _gameRepo.GetGameById((Guid)id, UserName);

            if (game is not null)
            {
                Game = game;

                return Task.FromResult<IActionResult>(Page());
            }

            return Task.FromResult<IActionResult>(NotFound());
        }

        public Task<IActionResult> OnPostAsync(Guid? id)
        {
            if (id == null)
            {
                return Task.FromResult<IActionResult>(NotFound());
            }

            _gameRepo.DeleteGame((Guid)id, UserName);


            var route = "./Index";
            if (UserName != "ADMIN")
            {
                route = "../LoadGames";
            }

            return Task.FromResult<IActionResult>(RedirectToPage(route, new { UserName }));
        }
    }
}