using System.ComponentModel.DataAnnotations;

namespace MinhasVenda.Application.ViewModels;

public class ClienteViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome do cliente.")]
    [MaxLength(120, ErrorMessage = "O nome deve ter no maximo 120 caracteres.")]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(30, ErrorMessage = "O telefone deve ter no maximo 30 caracteres.")]
    [Display(Name = "Telefone")]
    public string? Telefone { get; set; }

    public bool Ativo { get; set; } = true;
}
