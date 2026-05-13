namespace MinhasVenda.Domain.Base;

public abstract class EntidadeBase
{
    public int Id { get; set; }
    public DateTime DataCadastro { get; set; } = DateTime.Now;
    public DateTime? DataAtualizacao { get; set; }
    public bool Ativo { get; set; } = true;

    public void Inativar()
    {
        Ativo = false;
        DataAtualizacao = DateTime.Now;
    }

    public void MarcarAtualizacao()
    {
        DataAtualizacao = DateTime.Now;
    }
}
