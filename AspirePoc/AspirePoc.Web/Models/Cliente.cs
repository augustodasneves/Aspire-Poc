using System.ComponentModel.DataAnnotations;

namespace AspirePoc.Web.Models;

public class Cliente
{
    public int Id { get; set; }

    [Required]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public string? Telefone { get; set; }

    public DateTime DataCadastro { get; set; }
}
