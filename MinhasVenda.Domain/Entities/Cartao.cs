using MinhasVenda.Domain.Base;

namespace MinhasVenda.Domain.Entities;

public class Cartao : EntidadeBase
{
    public string NomeCartao { get; set; } = string.Empty;
    public string? Bandeira { get; set; }
    public decimal Limite { get; set; }
    public int DiaFechamento { get; set; }
    public int DiaVencimento { get; set; }
    public string? Observacao { get; set; }

    public ICollection<CartaoEmprestado> CartoesEmprestados { get; set; } = new List<CartaoEmprestado>();
}
