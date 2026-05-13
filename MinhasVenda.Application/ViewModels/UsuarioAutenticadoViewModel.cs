namespace MinhasVenda.Application.ViewModels;

public class UsuarioAutenticadoViewModel
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public bool Administrador { get; set; }
}
