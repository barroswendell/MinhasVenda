using MinhasVenda.Domain.Base;

namespace MinhasVenda.Domain.Entities;

public class Usuario : EntidadeBase
{
    public string Nome { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public string Salt { get; set; } = string.Empty;
    public bool Administrador { get; set; }
    public DateTime? UltimoAcesso { get; set; }
}
