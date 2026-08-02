using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using DAL;
using Domain;

namespace WebApp.Pages_Games
{
    public class CreateModel : PageModel
    {
        private readonly DAL.AppDbContext _context;
        private readonly IConfigRepo _configRepo;
        private readonly IGameRepo _gameRepo;

        public CreateModel(DAL.AppDbContext context, IConfigRepo configRepo, IGameRepo gameRepo)
        {
            _context = context;
            _configRepo = configRepo;
            _gameRepo = gameRepo;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Game Game { get; set; } = default!;
        [BindProperty(SupportsGet = true)] public string UserName { get; set; } = null!;


        // For more information, see https://aka.ms/RazorPagesCRUD.
        public Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Task.FromResult<IActionResult>(Page());
            }
            
            Game.CreatedAt = DateTime.Now;
            Game.ModifiedAt = DateTime.Now;

            _gameRepo.SaveGame(Game.GameState, UserName);

            return Task.FromResult<IActionResult>(RedirectToPage("./Index"));
        }
    }
}
