using System.ComponentModel.DataAnnotations;
using MinhasVenda.Domain.Enums;

namespace MinhasVenda.Application.ViewModels;

public class CartaoEmprestadoViewModel
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecione um cartao.")]
    [Display(Name = "Cartao")]
    public int CartaoId { get; set; }

    [Display(Name = "Cartao")]
    public string? CartaoNome { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecione um cliente.")]
    [Display(Name = "Cliente")]
    public int ClienteId { get; set; }

    [Display(Name = "Cliente")]
    public string? ClienteNome { get; set; }

    [Range(typeof(decimal), "0,01", "999999999999,99", ErrorMessage = "O valor utilizado deve ser maior que zero.")]
    [Display(Name = "Valor utilizado")]
    public decimal ValorUtilizado { get; set; }

    [Required(ErrorMessage = "Informe a data de utilizacao.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data de utilizacao")]
    public DateTime DataUtilizacao { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Informe a data de vencimento.")]
    [DataType(DataType.Date)]
    [Display(Name = "Vencimento")]
    public DateTime DataVencimento { get; set; } = DateTime.Today;

    [Range(typeof(decimal), "0", "999999999999,99", ErrorMessage = "O valor pago nao pode ser negativo.")]
    [Display(Name = "Valor pago")]
    public decimal ValorPago { get; set; }

    [Display(Name = "Valor restante")]
    public decimal ValorRestante { get; set; }

    [Display(Name = "Status")]
    public StatusCartaoEmprestado StatusCartaoEmprestado { get; set; } = StatusCartaoEmprestado.Pendente;

    [MaxLength(500, ErrorMessage = "A observacao deve ter no maximo 500 caracteres.")]
    [Display(Name = "Observacao")]
    public string? Observacao { get; set; }

    public bool Ativo { get; set; } = true;
}
