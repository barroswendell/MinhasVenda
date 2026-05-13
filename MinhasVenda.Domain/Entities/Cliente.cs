using MinhasVenda.Domain.Base;

namespace MinhasVenda.Domain.Entities;

public class Cliente : EntidadeBase
{
    public string Nome { get; set; } = string.Empty;
    public string? Telefone { get; set; }

    public ICollection<Venda> Vendas { get; set; } = new List<Venda>();
    public ICollection<Emprestimo> Emprestimos { get; set; } = new List<Emprestimo>();
    public ICollection<CartaoEmprestado> CartoesEmprestados { get; set; } = new List<CartaoEmprestado>();
}
