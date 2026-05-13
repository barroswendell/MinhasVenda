using MinhasVenda.Application.Interfaces;
using MinhasVenda.Application.ViewModels;
using MinhasVenda.Domain.Entities;
using MinhasVenda.Domain.Enums;
using MinhasVenda.Domain.Interfaces;

namespace MinhasVenda.Application.Services;

public class VendaService : IVendaService
{
    private readonly IVendaRepository _vendaRepository;

    public VendaService(IVendaRepository vendaRepository)
    {
        _vendaRepository = vendaRepository;
    }

    public async Task<List<VendaViewModel>> ObterTodosAsync(int? clienteId, StatusVenda? status, DateTime? inicio, DateTime? fim)
    {
        var vendas = await _vendaRepository.ObterComClienteAsync(clienteId, status, inicio, fim);
        return vendas.Select(Mapear).ToList();
    }

    public async Task<VendaViewModel?> ObterPorIdAsync(int id)
    {
        var venda = await _vendaRepository.ObterPorIdComClienteAsync(id);
        return venda is null ? null : Mapear(venda);
    }

    public async Task CriarAsync(VendaViewModel viewModel)
    {
        Validar(viewModel);

        var venda = new Venda();
        Aplicar(viewModel, venda);
        venda.Calcular();

        await _vendaRepository.AdicionarAsync(venda);
        await _vendaRepository.SalvarAlteracoesAsync();
    }

    public async Task AtualizarAsync(VendaViewModel viewModel)
    {
        Validar(viewModel);

        var venda = await _vendaRepository.ObterPorIdAsync(viewModel.Id)
            ?? throw new KeyNotFoundException("Venda nao encontrada.");

        Aplicar(viewModel, venda);
        venda.Calcular();
        venda.MarcarAtualizacao();

        _vendaRepository.Atualizar(venda);
        await _vendaRepository.SalvarAlteracoesAsync();
    }

    public async Task InativarAsync(int id)
    {
        var venda = await _vendaRepository.ObterPorIdAsync(id)
            ?? throw new KeyNotFoundException("Venda nao encontrada.");

        venda.Inativar();
        _vendaRepository.Atualizar(venda);
        await _vendaRepository.SalvarAlteracoesAsync();
    }

    public async Task RegistrarPagamentoAsync(int id, decimal valorPagamento)
    {
        if (valorPagamento <= 0)
        {
            throw new InvalidOperationException("Informe um valor de pagamento maior que zero.");
        }

        var venda = await _vendaRepository.ObterPorIdAsync(id)
            ?? throw new KeyNotFoundException("Venda nao encontrada.");

        venda.ValorPago += valorPagamento;
        venda.Calcular();
        venda.MarcarAtualizacao();

        _vendaRepository.Atualizar(venda);
        await _vendaRepository.SalvarAlteracoesAsync();
    }

    private static void Aplicar(VendaViewModel viewModel, Venda venda)
    {
        venda.ClienteId = viewModel.ClienteId;
        venda.ProdutoId = viewModel.ProdutoId;
        venda.ValorTotal = viewModel.ValorTotal;
        venda.ValorPago = viewModel.TeveEntrada ? viewModel.ValorPago : 0;
        venda.FormaPagamento = viewModel.FormaPagamento;
        venda.DataVenda = viewModel.DataVenda;
        venda.DataVencimento = viewModel.DataVencimento;
        venda.Observacao = viewModel.Observacao?.Trim();
    }

    private static void Validar(VendaViewModel viewModel)
    {
        if (!viewModel.ProdutoId.HasValue || viewModel.ProdutoId <= 0)
        {
            throw new InvalidOperationException("Selecione um produto.");
        }

        if (!viewModel.TeveEntrada)
        {
            viewModel.ValorPago = 0;
            return;
        }

        if (viewModel.ValorPago < 0)
        {
            throw new InvalidOperationException("O valor da entrada nao pode ser negativo.");
        }
    }

    private static VendaViewModel Mapear(Venda venda)
    {
        venda.Calcular();
        return new VendaViewModel
        {
            Id = venda.Id,
            ClienteId = venda.ClienteId,
            ClienteNome = venda.Cliente?.Nome,
            ProdutoId = venda.ProdutoId,
            ProdutoNome = venda.Produto?.Nome,
            ValorTotal = venda.ValorTotal,
            ValorPago = venda.ValorPago,
            TeveEntrada = venda.ValorPago > 0,
            ValorRestante = venda.ValorRestante,
            FormaPagamento = venda.FormaPagamento,
            DataVenda = venda.DataVenda,
            DataVencimento = venda.DataVencimento,
            StatusVenda = venda.StatusVenda,
            Observacao = venda.Observacao,
            Ativo = venda.Ativo
        };
    }
}
