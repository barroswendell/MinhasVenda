using System.ComponentModel.DataAnnotations;

namespace MinhasVenda.Application.ViewModels;

public class PagamentoViewModel
{
    public int Id { get; set; }
    public string? Descricao { get; set; }
    public decimal ValorTotal { get; set; }
    public decimal ValorPagoAtual { get; set; }
    public decimal ValorRestante { get; set; }

    [Range(typeof(decimal), "0,01", "999999999999,99", ErrorMessage = "Informe um valor de pagamento maior que zero.")]
    [Display(Name = "Novo pagamento")]
    public decimal ValorPagamento { get; set; }
}
