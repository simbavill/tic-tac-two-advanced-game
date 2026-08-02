using DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApp.Pages;

public class ChooseGameMode : PageModel
{
    private readonly IConfigRepo _configRepo;

    public ChooseGameMode(IConfigRepo configRepo)
    {
        _configRepo = configRepo;
    }

    [BindProperty(SupportsGet = true)] public string UserName { get; set; } = null!;
    [BindProperty] public string ConfigName { get; set; } = null!;
    public SelectList ConfigSelectList { get; set; } = null!;
    
    public int? ModeId { get; set; } = null!;
    public SelectList ModeSelectList { get; set; } = null!;


    public void OnGet()
    {
        var configNames = _configRepo.GetConfigNames(UserName);
        ConfigSelectList = new SelectList(configNames);

        var modeNames = new[]
        {
            (1, "1. Human vs Human (local)"),
            (2, "2. Human vs Human (multiplayer)"),
            (3, "3. Human vs AI"),
            (4, "4. AI vs AI")
        };

        ModeSelectList = new SelectList(
            modeNames.Select(mode => new 
                { Id = mode.Item1, Name = mode.Item2.Substring(3) }
            ),
            "Id", 
            "Name" 
        );
    }
    
    public IActionResult OnPost(int? modeId)
    {
        ModeId = modeId;
        return RedirectToPage("./CreateGame", new { UserName, ConfigName, ModeId });
    }
}