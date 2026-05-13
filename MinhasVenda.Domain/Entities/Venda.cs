using MinhasVenda.Domain.Base;
using MinhasVenda.Domain.Enums;

namespace MinhasVenda.Domain.Entities;

public class Venda : EntidadeBase
{
    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }
    public int? ProdutoId { get; set; }
    public Produto? Produto { get; set; }
    public decimal ValorTotal { get; set; }
    public decimal ValorPago { get; set; }
    public decimal ValorRestante { get; set; }
    public FormaPagamento FormaPagamento { get; set; }
    public DateTime DataVenda { get; set; } = DateTime.Today;
    public DateTime DataVencimento { get; set; } = DateTime.Today;
    public StatusVenda StatusVenda { get; set; } = StatusVenda.Pendente;
    public string? Observacao { get; set; }

    public void Calcular()
    {
        if (ValorTotal <= 0)
        {
            throw new InvalidOperationException("O valor total da venda deve ser maior que zero.");
        }

        ValorPago = Math.Max(0, Math.Min(ValorPago, ValorTotal));
        ValorRestante = ValorTotal - ValorPago;

        StatusVenda = ValorRestante <= 0
            ? StatusVenda.Pago
            : ValorPago > 0
                ? StatusVenda.ParcialmentePago
                : StatusVenda.Pendente;

        if (DataVencimento.Date < DateTime.Today && ValorRestante > 0)
        {
            StatusVenda = StatusVenda.Vencido;
        }
    }
}
