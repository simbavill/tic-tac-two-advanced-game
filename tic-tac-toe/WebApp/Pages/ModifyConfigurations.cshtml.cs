using DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Domain;

namespace WebApp.Pages
{
    public class ModifyConfigurations : PageModel
    {
        private readonly DAL.AppDbContext _ctx;
        private readonly IConfigRepo _configRepo;


        public ModifyConfigurations(DAL.AppDbContext ctx, IConfigRepo configRepo)
        {
            _ctx = ctx;
            _configRepo = configRepo;
        }

        [BindProperty(SupportsGet = true)] public string UserName { get; set; } = null!;

        public List<Config> Config { get;set; } = null!;

        public void OnGet()
        {
            Config = _configRepo.GetConfigs(UserName);
            
            if (!Config.Any())
            {
                _configRepo.CheckAndCreateInitialConfig();
            }
        }
    }
}