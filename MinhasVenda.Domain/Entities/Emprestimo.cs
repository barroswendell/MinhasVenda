using MinhasVenda.Domain.Base;
using MinhasVenda.Domain.Enums;

namespace MinhasVenda.Domain.Entities;

public class Emprestimo : EntidadeBase
{
    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }
    public decimal ValorEmprestado { get; set; }
    public decimal PorcentagemJuros { get; set; }
    public decimal ValorJuros { get; set; }
    public decimal ValorTotalComJuros { get; set; }
    public decimal ValorPago { get; set; }
    public decimal ValorRestante { get; set; }
    public DateTime DataEmprestimo { get; set; } = DateTime.Today;
    public DateTime DataVencimento { get; set; } = DateTime.Today;
    public StatusEmprestimo StatusEmprestimo { get; set; } = StatusEmprestimo.Pendente;
    public string? Observacao { get; set; }

    public void Calcular()
    {
        if (ValorEmprestado <= 0)
        {
            throw new InvalidOperationException("O valor emprestado deve ser maior que zero.");
        }

        if (PorcentagemJuros < 0)
        {
            throw new InvalidOperationException("A porcentagem de juros nao pode ser negativa.");
        }

        ValorJuros = ValorEmprestado * PorcentagemJuros / 100;
        ValorTotalComJuros = ValorEmprestado + ValorJuros;
        ValorPago = Math.Max(0, Math.Min(ValorPago, ValorTotalComJuros));
        ValorRestante = ValorTotalComJuros - ValorPago;

        StatusEmprestimo = ValorRestante <= 0
            ? StatusEmprestimo.Pago
            : ValorPago > 0
                ? StatusEmprestimo.ParcialmentePago
                : StatusEmprestimo.Pendente;

        if (DataVencimento.Date < DateTime.Today && ValorRestante > 0)
        {
            StatusEmprestimo = StatusEmprestimo.Vencido;
        }
    }
}
