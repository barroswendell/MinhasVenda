using MinhasVenda.Domain.Base;
using MinhasVenda.Domain.Enums;

namespace MinhasVenda.Domain.Entities;

public class CartaoEmprestado : EntidadeBase
{
    public int CartaoId { get; set; }
    public Cartao? Cartao { get; set; }
    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }
    public decimal ValorUtilizado { get; set; }
    public DateTime DataUtilizacao { get; set; } = DateTime.Today;
    public DateTime DataVencimento { get; set; } = DateTime.Today;
    public decimal ValorPago { get; set; }
    public decimal ValorRestante { get; set; }
    public StatusCartaoEmprestado StatusCartaoEmprestado { get; set; } = StatusCartaoEmprestado.Pendente;
    public string? Observacao { get; set; }

    public void Calcular()
    {
        if (ValorUtilizado <= 0)
        {
            throw new InvalidOperationException("O valor utilizado deve ser maior que zero.");
        }

        ValorPago = Math.Max(0, Math.Min(ValorPago, ValorUtilizado));
        ValorRestante = ValorUtilizado - ValorPago;

        StatusCartaoEmprestado = ValorRestante <= 0
            ? StatusCartaoEmprestado.Pago
            : ValorPago > 0
                ? StatusCartaoEmprestado.ParcialmentePago
                : StatusCartaoEmprestado.Pendente;

        if (DataVencimento.Date < DateTime.Today && ValorRestante > 0)
        {
            StatusCartaoEmprestado = StatusCartaoEmprestado.Vencido;
        }
    }
}
