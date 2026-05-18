using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AspirePoc.Web.Services;
using AspirePoc.Web.Models;

namespace AspirePoc.Web.Pages.Clientes;

public class DeleteModel : PageModel
{
    private readonly ClienteService _service;

    public DeleteModel(ClienteService service)
    {
        _service = service;
    }

    public Cliente Cliente { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var cliente = await _service.GetByIdAsync(id);
        if (cliente == null) return NotFound();

        Cliente = cliente;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        await _service.DeleteAsync(id);
        return RedirectToPage("./Index");
    }
}
