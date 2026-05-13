using System.ComponentModel.DataAnnotations;

namespace MinhasVenda.Application.ViewModels;

public class CartaoViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome do cartao.")]
    [MaxLength(120, ErrorMessage = "O nome do cartao deve ter no maximo 120 caracteres.")]
    [Display(Name = "Nome do cartao")]
    public string NomeCartao { get; set; } = string.Empty;

    [MaxLength(60, ErrorMessage = "A bandeira deve ter no maximo 60 caracteres.")]
    [Display(Name = "Bandeira")]
    public string? Bandeira { get; set; }

    [Range(typeof(decimal), "0", "999999999999,99", ErrorMessage = "O limite nao pode ser negativo.")]
    [Display(Name = "Limite")]
    public decimal Limite { get; set; }

    [Range(1, 31, ErrorMessage = "O dia de fechamento deve estar entre 1 e 31.")]
    [Display(Name = "Dia de fechamento")]
    public int DiaFechamento { get; set; } = 1;

    [Range(1, 31, ErrorMessage = "O dia de vencimento deve estar entre 1 e 31.")]
    [Display(Name = "Dia de vencimento")]
    public int DiaVencimento { get; set; } = 1;

    [MaxLength(500, ErrorMessage = "A observacao deve ter no maximo 500 caracteres.")]
    [Display(Name = "Observacao")]
    public string? Observacao { get; set; }

    public bool Ativo { get; set; } = true;
}
