using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using DAL;
using Domain;

namespace WebApp.Pages_Configs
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
        public Config Config { get; set; } = default!;
        [BindProperty(SupportsGet = true)] public string UserName { get; set; } = null!;


        // For more information, see https://aka.ms/RazorPagesCRUD.
        public Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Task.FromResult<IActionResult>(Page());
            }
            
            Config.CreatedAt = DateTime.Now;
            Config.ModifiedAt = DateTime.Now;
            Config.UserName = UserName;
            Config.BoardSizeHeight = Config.BoardSizeWidth;

            _configRepo.SaveConfig(Config, UserName);

            var route = "./Index";
            if (UserName != "ADMIN") { route = "../ModifyConfigurations";}

            return Task.FromResult<IActionResult>(RedirectToPage(route, new { UserName }));
        }
    }
}
