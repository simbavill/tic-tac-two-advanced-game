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
    public class IndexModel : PageModel
    {
        private readonly DAL.AppDbContext _context;
        private readonly IConfigRepo _configRepo;
        private readonly IGameRepo _gameRepo;

        public IndexModel(DAL.AppDbContext context, IConfigRepo configRepo, IGameRepo gameRepo)
        {
            _context = context;
            _configRepo = configRepo;
            _gameRepo = gameRepo;
        }

        public IList<Config> Config { get;set; } = default!;
        [BindProperty(SupportsGet = true)] public string UserName { get; set; } = null!;


        public Task OnGetAsync()
        {
            Config = _configRepo.GetConfigs(UserName);
            
            if (!Config.Any())
            {
                _configRepo.CheckAndCreateInitialConfig();
            }

            return Task.CompletedTask;
        }
    }
}
