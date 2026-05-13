using System.ComponentModel.DataAnnotations;
using MinhasVenda.Domain.Enums;

namespace MinhasVenda.Application.ViewModels;

public class VendaViewModel
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecione um cliente.")]
    [Display(Name = "Cliente")]
    public int ClienteId { get; set; }

    [Display(Name = "Cliente")]
    public string? ClienteNome { get; set; }

    [Required(ErrorMessage = "Selecione um produto.")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecione um produto.")]
    [Display(Name = "Produto")]
    public int? ProdutoId { get; set; }

    [Display(Name = "Produto")]
    public string? ProdutoNome { get; set; }

    [Range(typeof(decimal), "0,01", "999999999999,99", ErrorMessage = "O valor total deve ser maior que zero.")]
    [Display(Name = "Valor total")]
    public decimal ValorTotal { get; set; }

    [Range(typeof(decimal), "0", "999999999999,99", ErrorMessage = "O valor pago nao pode ser negativo.")]
    [Display(Name = "Valor pago")]
    public decimal ValorPago { get; set; }

    [Display(Name = "Teve entrada?")]
    public bool TeveEntrada { get; set; }

    [Display(Name = "Valor restante")]
    public decimal ValorRestante { get; set; }

    [Display(Name = "Forma de pagamento")]
    public FormaPagamento FormaPagamento { get; set; } = FormaPagamento.Dinheiro;

    [Required(ErrorMessage = "Informe a data da venda.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data da venda")]
    public DateTime DataVenda { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Informe a data de vencimento.")]
    [DataType(DataType.Date)]
    [Display(Name = "Vencimento")]
    public DateTime DataVencimento { get; set; } = DateTime.Today;

    [Display(Name = "Status")]
    public StatusVenda StatusVenda { get; set; } = StatusVenda.Pendente;

    [MaxLength(500, ErrorMessage = "A observacao deve ter no maximo 500 caracteres.")]
    [Display(Name = "Observacao")]
    public string? Observacao { get; set; }

    public bool Ativo { get; set; } = true;
}
