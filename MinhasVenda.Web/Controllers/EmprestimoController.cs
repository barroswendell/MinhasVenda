using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MinhasVenda.Application.Interfaces;
using MinhasVenda.Application.ViewModels;
using MinhasVenda.Domain.Enums;

namespace MinhasVenda.Web.Controllers;

public class EmprestimoController : Controller
{
    private readonly IEmprestimoService _emprestimoService;
    private readonly IClienteService _clienteService;

    public EmprestimoController(IEmprestimoService emprestimoService, IClienteService clienteService)
    {
        _emprestimoService = emprestimoService;
        _clienteService = clienteService;
    }

    public async Task<IActionResult> Index(int? clienteId, StatusEmprestimo? status, DateTime? inicio, DateTime? fim)
    {
        ViewBag.Clientes = await ObterClientesSelectAsync(clienteId);
        ViewBag.Status = status;
        ViewBag.Inicio = inicio?.ToString("yyyy-MM-dd");
        ViewBag.Fim = fim?.ToString("yyyy-MM-dd");
        return View(await _emprestimoService.ObterTodosAsync(clienteId, status, inicio, fim));
    }

    public async Task<IActionResult> Create()
    {
        await CarregarClientesAsync();
        return View(new EmprestimoViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EmprestimoViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            await CarregarClientesAsync(viewModel.ClienteId);
            return View(viewModel);
        }

        try
        {
            await _emprestimoService.CriarAsync(viewModel);
            TempData["MensagemSucesso"] = "Emprestimo cadastrado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CarregarClientesAsync(viewModel.ClienteId);
            return View(viewModel);
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var emprestimo = await _emprestimoService.ObterPorIdAsync(id);
        if (emprestimo is null)
        {
            return NotFound();
        }

        await CarregarClientesAsync(emprestimo.ClienteId);
        return View(emprestimo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EmprestimoViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            await CarregarClientesAsync(viewModel.ClienteId);
            return View(viewModel);
        }

        try
        {
            await _emprestimoService.AtualizarAsync(viewModel);
            TempData["MensagemSucesso"] = "Emprestimo atualizado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CarregarClientesAsync(viewModel.ClienteId);
            return View(viewModel);
        }
    }

    public async Task<IActionResult> Details(int id)
    {
        var emprestimo = await _emprestimoService.ObterPorIdAsync(id);
        return emprestimo is null ? NotFound() : View(emprestimo);
    }

    public async Task<IActionResult> RegistrarPagamento(int id)
    {
        var emprestimo = await _emprestimoService.ObterPorIdAsync(id);
        if (emprestimo is null)
        {
            return NotFound();
        }

        return View(new PagamentoViewModel
        {
            Id = emprestimo.Id,
            Descricao = emprestimo.ClienteNome,
            ValorTotal = emprestimo.ValorTotalComJuros,
            ValorPagoAtual = emprestimo.ValorPago,
            ValorRestante = emprestimo.ValorRestante
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarPagamento(PagamentoViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        await _emprestimoService.RegistrarPagamentoAsync(viewModel.Id, viewModel.ValorPagamento);
        TempData["MensagemSucesso"] = "Pagamento registrado com sucesso.";
        return RedirectToAction(nameof(Details), new { id = viewModel.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Inativar(int id)
    {
        await _emprestimoService.InativarAsync(id);
        TempData["MensagemSucesso"] = "Emprestimo inativado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    private async Task CarregarClientesAsync(int? selecionado = null)
    {
        ViewBag.Clientes = await ObterClientesSelectAsync(selecionado);
    }

    private async Task<SelectList> ObterClientesSelectAsync(int? selecionado = null)
    {
        var clientes = await _clienteService.ObterAtivosAsync();
        return new SelectList(clientes, "Id", "Nome", selecionado);
    }
}
