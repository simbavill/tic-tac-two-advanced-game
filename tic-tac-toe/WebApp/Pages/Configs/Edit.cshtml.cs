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

namespace WebApp.Pages_Configs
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
        public Config Config { get; set; } = default!;
        [BindProperty(SupportsGet = true)] public string UserName { get; set; } = null!;


        public Task<IActionResult> OnGetAsync(Guid? id)
        {
            if (id == null)
            {
                return Task.FromResult<IActionResult>(NotFound());
            }

            var config = _configRepo.GetConfigById((Guid)id, UserName);
            if (config == null)
            {
                return Task.FromResult<IActionResult>(NotFound());
            }
            Config = config;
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

            _configRepo.UpdateConfig(Config, UserName);
            
            var route = "./Index";
            if (UserName != "ADMIN") { route = "../ModifyConfigurations";}

            return Task.FromResult<IActionResult>(RedirectToPage(route, new { UserName }));
        }

        private bool ConfigExists(Guid id)
        {
            return _configRepo.GetConfigById(id, UserName) != null;
        }
    }
}
