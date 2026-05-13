using MinhasVenda.Application.Interfaces;
using MinhasVenda.Application.ViewModels;
using MinhasVenda.Domain.Entities;
using MinhasVenda.Domain.Enums;
using MinhasVenda.Domain.Interfaces;

namespace MinhasVenda.Application.Services;

public class EmprestimoService : IEmprestimoService
{
    private readonly IEmprestimoRepository _emprestimoRepository;

    public EmprestimoService(IEmprestimoRepository emprestimoRepository)
    {
        _emprestimoRepository = emprestimoRepository;
    }

    public async Task<List<EmprestimoViewModel>> ObterTodosAsync(int? clienteId, StatusEmprestimo? status, DateTime? inicio, DateTime? fim)
    {
        var emprestimos = await _emprestimoRepository.ObterComClienteAsync(clienteId, status, inicio, fim);
        return emprestimos.Select(Mapear).ToList();
    }

    public async Task<EmprestimoViewModel?> ObterPorIdAsync(int id)
    {
        var emprestimo = await _emprestimoRepository.ObterPorIdComClienteAsync(id);
        return emprestimo is null ? null : Mapear(emprestimo);
    }

    public async Task CriarAsync(EmprestimoViewModel viewModel)
    {
        var emprestimo = new Emprestimo();
        Aplicar(viewModel, emprestimo);
        emprestimo.Calcular();

        await _emprestimoRepository.AdicionarAsync(emprestimo);
        await _emprestimoRepository.SalvarAlteracoesAsync();
    }

    public async Task AtualizarAsync(EmprestimoViewModel viewModel)
    {
        var emprestimo = await _emprestimoRepository.ObterPorIdAsync(viewModel.Id)
            ?? throw new KeyNotFoundException("Emprestimo nao encontrado.");

        Aplicar(viewModel, emprestimo);
        emprestimo.Calcular();
        emprestimo.MarcarAtualizacao();

        _emprestimoRepository.Atualizar(emprestimo);
        await _emprestimoRepository.SalvarAlteracoesAsync();
    }

    public async Task InativarAsync(int id)
    {
        var emprestimo = await _emprestimoRepository.ObterPorIdAsync(id)
            ?? throw new KeyNotFoundException("Emprestimo nao encontrado.");

        emprestimo.Inativar();
        _emprestimoRepository.Atualizar(emprestimo);
        await _emprestimoRepository.SalvarAlteracoesAsync();
    }

    public async Task RegistrarPagamentoAsync(int id, decimal valorPagamento)
    {
        if (valorPagamento <= 0)
        {
            throw new InvalidOperationException("Informe um valor de pagamento maior que zero.");
        }

        var emprestimo = await _emprestimoRepository.ObterPorIdAsync(id)
            ?? throw new KeyNotFoundException("Emprestimo nao encontrado.");

        emprestimo.ValorPago += valorPagamento;
        emprestimo.Calcular();
        emprestimo.MarcarAtualizacao();

        _emprestimoRepository.Atualizar(emprestimo);
        await _emprestimoRepository.SalvarAlteracoesAsync();
    }

    private static void Aplicar(EmprestimoViewModel viewModel, Emprestimo emprestimo)
    {
        emprestimo.ClienteId = viewModel.ClienteId;
        emprestimo.ValorEmprestado = viewModel.ValorEmprestado;
        emprestimo.PorcentagemJuros = viewModel.PorcentagemJuros;
        emprestimo.ValorPago = viewModel.ValorPago;
        emprestimo.DataEmprestimo = viewModel.DataEmprestimo;
        emprestimo.DataVencimento = viewModel.DataVencimento;
        emprestimo.Observacao = viewModel.Observacao?.Trim();
    }

    private static EmprestimoViewModel Mapear(Emprestimo emprestimo)
    {
        emprestimo.Calcular();
        return new EmprestimoViewModel
        {
            Id = emprestimo.Id,
            ClienteId = emprestimo.ClienteId,
            ClienteNome = emprestimo.Cliente?.Nome,
            ValorEmprestado = emprestimo.ValorEmprestado,
            PorcentagemJuros = emprestimo.PorcentagemJuros,
            ValorJuros = emprestimo.ValorJuros,
            ValorTotalComJuros = emprestimo.ValorTotalComJuros,
            ValorPago = emprestimo.ValorPago,
            ValorRestante = emprestimo.ValorRestante,
            DataEmprestimo = emprestimo.DataEmprestimo,
            DataVencimento = emprestimo.DataVencimento,
            StatusEmprestimo = emprestimo.StatusEmprestimo,
            Observacao = emprestimo.Observacao,
            Ativo = emprestimo.Ativo
        };
    }
}
