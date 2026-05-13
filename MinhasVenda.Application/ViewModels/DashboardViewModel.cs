namespace MinhasVenda.Application.ViewModels;

public class DashboardViewModel
{
    public decimal TotalVendido { get; set; }
    public decimal TotalPagoVendas { get; set; }
    public decimal TotalFaltandoVendas { get; set; }
    public int QuantidadeVendasPendentes { get; set; }
    public int QuantidadeVendasVencidas { get; set; }

    public decimal TotalEmprestado { get; set; }
    public decimal TotalJurosPrevisto { get; set; }
    public decimal TotalComJuros { get; set; }
    public decimal TotalPagoEmprestimos { get; set; }
    public decimal TotalFaltandoEmprestimos { get; set; }
    public int QuantidadeEmprestimosPendentes { get; set; }
    public int QuantidadeEmprestimosVencidos { get; set; }

    public decimal TotalUtilizadoCartoes { get; set; }
    public decimal TotalPagoCartoes { get; set; }
    public decimal TotalFaltandoCartoes { get; set; }
    public int QuantidadeCartoesPendentes { get; set; }
    public int QuantidadeCartoesVencidos { get; set; }

    public decimal TotalGeralAReceber { get; set; }
    public decimal TotalGeralRecebido { get; set; }
    public decimal TotalGeralVencido { get; set; }
    public decimal TotalGeralPendente { get; set; }

    public List<AvisoDebitoViewModel> AvisosDebito { get; set; } = new();
}
