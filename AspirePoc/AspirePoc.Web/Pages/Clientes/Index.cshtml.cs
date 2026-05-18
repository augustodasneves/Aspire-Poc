using Microsoft.AspNetCore.Mvc.RazorPages;
using AspirePoc.Web.Services;
using AspirePoc.Web.Models;

namespace AspirePoc.Web.Pages.Clientes;

public class IndexModel : PageModel
{
    private readonly ClienteService _service;

    public IndexModel(ClienteService service)
    {
        _service = service;
    }

    public List<Cliente> Clientes { get; set; } = new();

    public async Task OnGetAsync()
    {
        var result = await _service.GetAllAsync();
        Clientes = result ?? new List<Cliente>();
    }
}
