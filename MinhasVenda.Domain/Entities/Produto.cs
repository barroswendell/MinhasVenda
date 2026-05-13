using MinhasVenda.Domain.Base;

namespace MinhasVenda.Domain.Entities;

public class Produto : EntidadeBase
{
    public string Nome { get; set; } = string.Empty;
    public decimal ValorSugerido { get; set; }
    public string? Observacao { get; set; }

    public ICollection<Venda> Vendas { get; set; } = new List<Venda>();
}
