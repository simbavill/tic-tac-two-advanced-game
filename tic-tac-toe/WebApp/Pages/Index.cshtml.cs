using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    
    [BindProperty(SupportsGet = true)] 
    public string? Error { get; set; }
    
    [BindProperty]
    public string? UserName { get; set; }
    

    public IndexModel(ILogger<IndexModel> logger)
    {
        _logger = logger;
    }
    

    public IActionResult OnGet()            
    {
        if (UserName != null)
        {
            return RedirectToPage("./Home", new { username = UserName });
        }
        
        return Page();
    }
    
    public IActionResult OnPost()
    {
        UserName = UserName?.Trim().ToUpper();
        
        if (!string.IsNullOrWhiteSpace(UserName))
        {
            return RedirectToPage("./Home", new { username = UserName });
        }

        Error = "Please enter a username!";
        return Page();
    }
}