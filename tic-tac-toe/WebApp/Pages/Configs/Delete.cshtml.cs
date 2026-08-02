using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using DAL;
using Domain;

namespace WebApp.Pages_Configs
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

        [BindProperty]
        public Config Config { get; set; } = default!;
        [BindProperty(SupportsGet = true)] public string UserName { get; set; } = null!;


        public Task<IActionResult> OnGetAsync(Guid? id)
        {
            if (id == null)
            {
                return Task.FromResult<IActionResult>(NotFound());
            }

            var config = _configRepo.GetConfigById((Guid)id, UserName);

            if (config is not null)
            {
                Config = config;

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

            var config = _configRepo.GetConfigById((Guid)id, UserName);
            if (config != null)
            {
                Config = config;
                _configRepo.DeleteConfigById((Guid)id, UserName);
            }

            var route = "./Index";
            if (UserName != "ADMIN") { route = "../ModifyConfigurations";}

            return Task.FromResult<IActionResult>(RedirectToPage(route, new { UserName }));
        }
    }
}
