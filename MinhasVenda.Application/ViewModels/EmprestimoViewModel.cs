using System.ComponentModel.DataAnnotations;
using MinhasVenda.Domain.Enums;

namespace MinhasVenda.Application.ViewModels;

public class EmprestimoViewModel
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecione um cliente.")]
    [Display(Name = "Cliente")]
    public int ClienteId { get; set; }

    [Display(Name = "Cliente")]
    public string? ClienteNome { get; set; }

    [Range(typeof(decimal), "0,01", "999999999999,99", ErrorMessage = "O valor emprestado deve ser maior que zero.")]
    [Display(Name = "Valor emprestado")]
    public decimal ValorEmprestado { get; set; }

    [Range(typeof(decimal), "0", "999999999999,99", ErrorMessage = "A porcentagem de juros nao pode ser negativa.")]
    [Display(Name = "Juros (%)")]
    public decimal PorcentagemJuros { get; set; }

    [Display(Name = "Valor dos juros")]
    public decimal ValorJuros { get; set; }

    [Display(Name = "Total com juros")]
    public decimal ValorTotalComJuros { get; set; }

    [Range(typeof(decimal), "0", "999999999999,99", ErrorMessage = "O valor pago nao pode ser negativo.")]
    [Display(Name = "Valor pago")]
    public decimal ValorPago { get; set; }

    [Display(Name = "Valor restante")]
    public decimal ValorRestante { get; set; }

    [Required(ErrorMessage = "Informe a data do emprestimo.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data do emprestimo")]
    public DateTime DataEmprestimo { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Informe a data de vencimento.")]
    [DataType(DataType.Date)]
    [Display(Name = "Vencimento")]
    public DateTime DataVencimento { get; set; } = DateTime.Today;

    [Display(Name = "Status")]
    public StatusEmprestimo StatusEmprestimo { get; set; } = StatusEmprestimo.Pendente;

    [MaxLength(500, ErrorMessage = "A observacao deve ter no maximo 500 caracteres.")]
    [Display(Name = "Observacao")]
    public string? Observacao { get; set; }

    public bool Ativo { get; set; } = true;
}
