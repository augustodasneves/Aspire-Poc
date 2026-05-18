using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AspirePoc.Web.Services;
using AspirePoc.Web.Models;

namespace AspirePoc.Web.Pages.Clientes;

public class CreateModel : PageModel
{
    private readonly ClienteService _service;

    public CreateModel(ClienteService service)
    {
        _service = service;
    }

    [BindProperty]
    public Cliente Cliente { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        await _service.CreateAsync(Cliente);
        return RedirectToPage("./Index");
    }
}
