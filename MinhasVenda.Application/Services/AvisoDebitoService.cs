using MinhasVenda.Application.Interfaces;
using MinhasVenda.Application.ViewModels;
using MinhasVenda.Domain.Enums;
using MinhasVenda.Domain.Interfaces;

namespace MinhasVenda.Application.Services;

public class AvisoDebitoService : IAvisoDebitoService
{
    private readonly IVendaRepository _vendaRepository;
    private readonly IEmprestimoRepository _emprestimoRepository;
    private readonly ICartaoEmprestadoRepository _cartaoEmprestadoRepository;

    public AvisoDebitoService(
        IVendaRepository vendaRepository,
        IEmprestimoRepository emprestimoRepository,
        ICartaoEmprestadoRepository cartaoEmprestadoRepository)
    {
        _vendaRepository = vendaRepository;
        _emprestimoRepository = emprestimoRepository;
        _cartaoEmprestadoRepository = cartaoEmprestadoRepository;
    }

    public async Task<List<AvisoDebitoViewModel>> ObterAvisosAsync()
    {
        var vendas = await _vendaRepository.ObterVencidasAsync();
        var emprestimos = await _emprestimoRepository.ObterVencidosAsync();
        var cartoes = await _cartaoEmprestadoRepository.ObterVencidosAsync();
        var avisos = new List<AvisoDebitoViewModel>();

        avisos.AddRange(vendas.Select(v =>
        {
            v.Calcular();
            return new AvisoDebitoViewModel
            {
                Cliente = v.Cliente?.Nome ?? "Cliente nao informado",
                Telefone = v.Cliente?.Telefone,
                TipoDivida = "Venda",
                ValorRestante = v.ValorRestante,
                DataVencimento = v.DataVencimento,
                Status = StatusVenda.Vencido.ToString()
            };
        }));

        avisos.AddRange(emprestimos.Select(e =>
        {
            e.Calcular();
            return new AvisoDebitoViewModel
            {
                Cliente = e.Cliente?.Nome ?? "Cliente nao informado",
                Telefone = e.Cliente?.Telefone,
                TipoDivida = "Emprestimo",
                ValorRestante = e.ValorRestante,
                DataVencimento = e.DataVencimento,
                Status = StatusEmprestimo.Vencido.ToString()
            };
        }));

        avisos.AddRange(cartoes.Select(c =>
        {
            c.Calcular();
            return new AvisoDebitoViewModel
            {
                Cliente = c.Cliente?.Nome ?? "Cliente nao informado",
                Telefone = c.Cliente?.Telefone,
                TipoDivida = "Cartao emprestado",
                ValorRestante = c.ValorRestante,
                DataVencimento = c.DataVencimento,
                Status = StatusCartaoEmprestado.Vencido.ToString()
            };
        }));

        return avisos
            .Where(a => a.ValorRestante > 0)
            .OrderBy(a => a.DataVencimento)
            .ThenBy(a => a.Cliente)
            .ToList();
    }
}
