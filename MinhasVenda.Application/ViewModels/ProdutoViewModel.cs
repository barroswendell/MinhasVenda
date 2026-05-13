using System.ComponentModel.DataAnnotations;

namespace MinhasVenda.Application.ViewModels;

public class ProdutoViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome do produto.")]
    [MaxLength(120, ErrorMessage = "O nome deve ter no maximo 120 caracteres.")]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "999999999999,99", ErrorMessage = "O valor sugerido nao pode ser negativo.")]
    [Display(Name = "Valor sugerido")]
    public decimal ValorSugerido { get; set; }

    [MaxLength(500, ErrorMessage = "A observacao deve ter no maximo 500 caracteres.")]
    [Display(Name = "Observacao")]
    public string? Observacao { get; set; }

    public bool Ativo { get; set; } = true;
}
