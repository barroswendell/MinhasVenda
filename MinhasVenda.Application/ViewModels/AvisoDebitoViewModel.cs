namespace MinhasVenda.Application.ViewModels;

public class AvisoDebitoViewModel
{
    public string Cliente { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public string TipoDivida { get; set; } = string.Empty;
    public decimal ValorRestante { get; set; }
    public DateTime DataVencimento { get; set; }
    public string Status { get; set; } = "Vencido";
}
