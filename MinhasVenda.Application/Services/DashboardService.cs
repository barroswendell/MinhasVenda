using MinhasVenda.Application.Interfaces;
using MinhasVenda.Application.ViewModels;
using MinhasVenda.Domain.Entities;
using MinhasVenda.Domain.Enums;
using MinhasVenda.Domain.Interfaces;

namespace MinhasVenda.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IVendaRepository _vendaRepository;
    private readonly IEmprestimoRepository _emprestimoRepository;
    private readonly ICartaoEmprestadoRepository _cartaoEmprestadoRepository;
    private readonly IAvisoDebitoService _avisoDebitoService;

    public DashboardService(
        IVendaRepository vendaRepository,
        IEmprestimoRepository emprestimoRepository,
        ICartaoEmprestadoRepository cartaoEmprestadoRepository,
        IAvisoDebitoService avisoDebitoService)
    {
        _vendaRepository = vendaRepository;
        _emprestimoRepository = emprestimoRepository;
        _cartaoEmprestadoRepository = cartaoEmprestadoRepository;
        _avisoDebitoService = avisoDebitoService;
    }

    public async Task<DashboardViewModel> ObterDashboardAsync()
    {
        var vendas = await _vendaRepository.ObterComClienteAsync(null, null, null, null);
        var emprestimos = await _emprestimoRepository.ObterComClienteAsync(null, null, null, null);
        var cartoes = await _cartaoEmprestadoRepository.ObterComRelacionamentosAsync(null, null, null);

        vendas.ForEach(v => v.Calcular());
        emprestimos.ForEach(e => e.Calcular());
        cartoes.ForEach(c => c.Calcular());

        var dashboard = new DashboardViewModel
        {
            TotalVendido = vendas.Sum(v => v.ValorTotal),
            TotalPagoVendas = vendas.Sum(v => v.ValorPago),
            TotalFaltandoVendas = vendas.Sum(v => v.ValorRestante),
            QuantidadeVendasPendentes = vendas.Count(v => v.StatusVenda is StatusVenda.Pendente or StatusVenda.ParcialmentePago),
            QuantidadeVendasVencidas = vendas.Count(v => v.StatusVenda == StatusVenda.Vencido),

            TotalEmprestado = emprestimos.Sum(e => e.ValorEmprestado),
            TotalJurosPrevisto = emprestimos.Sum(e => e.ValorJuros),
            TotalComJuros = emprestimos.Sum(e => e.ValorTotalComJuros),
            TotalPagoEmprestimos = emprestimos.Sum(e => e.ValorPago),
            TotalFaltandoEmprestimos = emprestimos.Sum(e => e.ValorRestante),
            QuantidadeEmprestimosPendentes = emprestimos.Count(e => e.StatusEmprestimo is StatusEmprestimo.Pendente or StatusEmprestimo.ParcialmentePago),
            QuantidadeEmprestimosVencidos = emprestimos.Count(e => e.StatusEmprestimo == StatusEmprestimo.Vencido),

            TotalUtilizadoCartoes = cartoes.Sum(c => c.ValorUtilizado),
            TotalPagoCartoes = cartoes.Sum(c => c.ValorPago),
            TotalFaltandoCartoes = cartoes.Sum(c => c.ValorRestante),
            QuantidadeCartoesPendentes = cartoes.Count(c => c.StatusCartaoEmprestado is StatusCartaoEmprestado.Pendente or StatusCartaoEmprestado.ParcialmentePago),
            QuantidadeCartoesVencidos = cartoes.Count(c => c.StatusCartaoEmprestado == StatusCartaoEmprestado.Vencido)
        };

        dashboard.TotalGeralAReceber = dashboard.TotalFaltandoVendas + dashboard.TotalFaltandoEmprestimos + dashboard.TotalFaltandoCartoes;
        dashboard.TotalGeralRecebido = dashboard.TotalPagoVendas + dashboard.TotalPagoEmprestimos + dashboard.TotalPagoCartoes;
        dashboard.TotalGeralVencido = vendas.Where(v => v.StatusVenda == StatusVenda.Vencido).Sum(v => v.ValorRestante)
            + emprestimos.Where(e => e.StatusEmprestimo == StatusEmprestimo.Vencido).Sum(e => e.ValorRestante)
            + cartoes.Where(c => c.StatusCartaoEmprestado == StatusCartaoEmprestado.Vencido).Sum(c => c.ValorRestante);
        dashboard.TotalGeralPendente = dashboard.TotalGeralAReceber - dashboard.TotalGeralVencido;
        dashboard.AvisosDebito = await _avisoDebitoService.ObterAvisosAsync();

        return dashboard;
    }

    private static List<AvisoDebitoViewModel> MontarAvisos(
        IEnumerable<Venda> vendas,
        IEnumerable<Emprestimo> emprestimos,
        IEnumerable<CartaoEmprestado> cartoes)
    {
        var avisos = new List<AvisoDebitoViewModel>();

        avisos.AddRange(vendas
            .Where(v => v.StatusVenda == StatusVenda.Vencido && v.ValorRestante > 0)
            .Select(v => new AvisoDebitoViewModel
            {
                Cliente = v.Cliente?.Nome ?? "Cliente nao informado",
                Telefone = v.Cliente?.Telefone,
                TipoDivida = "Venda",
                ValorRestante = v.ValorRestante,
                DataVencimento = v.DataVencimento
            }));

        avisos.AddRange(emprestimos
            .Where(e => e.StatusEmprestimo == StatusEmprestimo.Vencido && e.ValorRestante > 0)
            .Select(e => new AvisoDebitoViewModel
            {
                Cliente = e.Cliente?.Nome ?? "Cliente nao informado",
                Telefone = e.Cliente?.Telefone,
                TipoDivida = "Emprestimo",
                ValorRestante = e.ValorRestante,
                DataVencimento = e.DataVencimento
            }));

        avisos.AddRange(cartoes
            .Where(c => c.StatusCartaoEmprestado == StatusCartaoEmprestado.Vencido && c.ValorRestante > 0)
            .Select(c => new AvisoDebitoViewModel
            {
                Cliente = c.Cliente?.Nome ?? "Cliente nao informado",
                Telefone = c.Cliente?.Telefone,
                TipoDivida = "Cartao emprestado",
                ValorRestante = c.ValorRestante,
                DataVencimento = c.DataVencimento
            }));

        return avisos.OrderBy(a => a.DataVencimento).ThenBy(a => a.Cliente).ToList();
    }
}
