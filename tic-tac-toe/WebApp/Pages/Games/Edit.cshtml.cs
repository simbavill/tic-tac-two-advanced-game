using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DAL;
using Domain;

namespace WebApp.Pages_Games
{
    public class EditModel : PageModel
    {
        private readonly DAL.AppDbContext _context;
        private readonly IConfigRepo _configRepo;
        private readonly IGameRepo _gameRepo;

        public EditModel(DAL.AppDbContext context, IConfigRepo configRepo, IGameRepo gameRepo)
        {
            _context = context;
            _configRepo = configRepo;
            _gameRepo = gameRepo;
        }

        [BindProperty]
        public Game Game { get; set; } = default!;
        [BindProperty(SupportsGet = true)] public string UserName { get; set; } = null!;


        public Task<IActionResult> OnGetAsync(Guid? id)
        {
            if (id == null)
            {
                return Task.FromResult<IActionResult>(NotFound());
            }

            var game = _gameRepo.GetGameById((Guid)id, UserName);
            if (game == null)
            {
                return Task.FromResult<IActionResult>(NotFound());
            }
            Game = game;
            return Task.FromResult<IActionResult>(Page());
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Task.FromResult<IActionResult>(Page());
            }

            _gameRepo.SaveGame(Game.GameState, UserName, null, Game.Id);
            

            return Task.FromResult<IActionResult>(RedirectToPage("./Index"));
        }

        private bool GameExists(Guid id)
        {
            return _context.Games.Any(e => e.Id == id);
        }
    }
}
