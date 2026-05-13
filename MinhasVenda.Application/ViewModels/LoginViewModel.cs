using System.ComponentModel.DataAnnotations;

namespace MinhasVenda.Application.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Informe o usuario.")]
    [Display(Name = "Usuario")]
    public string Login { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a senha.")]
    [DataType(DataType.Password)]
    [Display(Name = "Senha")]
    public string Senha { get; set; } = string.Empty;

    [Display(Name = "Manter conectado")]
    public bool Lembrar { get; set; }
}
