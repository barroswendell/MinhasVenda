using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MinhasVenda.Application.Interfaces;
using MinhasVenda.Application.ViewModels;
using MinhasVenda.Domain.Enums;

namespace MinhasVenda.Web.Controllers;

public class CartaoEmprestadoController : Controller
{
    private readonly ICartaoEmprestadoService _cartaoEmprestadoService;
    private readonly IClienteService _clienteService;
    private readonly ICartaoService _cartaoService;

    public CartaoEmprestadoController(
        ICartaoEmprestadoService cartaoEmprestadoService,
        IClienteService clienteService,
        ICartaoService cartaoService)
    {
        _cartaoEmprestadoService = cartaoEmprestadoService;
        _clienteService = clienteService;
        _cartaoService = cartaoService;
    }

    public async Task<IActionResult> Index(int? clienteId, int? cartaoId, StatusCartaoEmprestado? status)
    {
        await CarregarListasAsync(clienteId, cartaoId);
        ViewBag.Status = status;
        return View(await _cartaoEmprestadoService.ObterTodosAsync(clienteId, cartaoId, status));
    }

    public async Task<IActionResult> Create()
    {
        await CarregarListasAsync();
        return View(new CartaoEmprestadoViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CartaoEmprestadoViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            await CarregarListasAsync(viewModel.ClienteId, viewModel.CartaoId);
            return View(viewModel);
        }

        try
        {
            await _cartaoEmprestadoService.CriarAsync(viewModel);
            TempData["MensagemSucesso"] = "Cartao emprestado registrado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CarregarListasAsync(viewModel.ClienteId, viewModel.CartaoId);
            return View(viewModel);
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var cartaoEmprestado = await _cartaoEmprestadoService.ObterPorIdAsync(id);
        if (cartaoEmprestado is null)
        {
            return NotFound();
        }

        await CarregarListasAsync(cartaoEmprestado.ClienteId, cartaoEmprestado.CartaoId);
        return View(cartaoEmprestado);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CartaoEmprestadoViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            await CarregarListasAsync(viewModel.ClienteId, viewModel.CartaoId);
            return View(viewModel);
        }

        try
        {
            await _cartaoEmprestadoService.AtualizarAsync(viewModel);
            TempData["MensagemSucesso"] = "Cartao emprestado atualizado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CarregarListasAsync(viewModel.ClienteId, viewModel.CartaoId);
            return View(viewModel);
        }
    }

    public async Task<IActionResult> Details(int id)
    {
        var cartaoEmprestado = await _cartaoEmprestadoService.ObterPorIdAsync(id);
        return cartaoEmprestado is null ? NotFound() : View(cartaoEmprestado);
    }

    public async Task<IActionResult> RegistrarPagamento(int id)
    {
        var cartaoEmprestado = await _cartaoEmprestadoService.ObterPorIdAsync(id);
        if (cartaoEmprestado is null)
        {
            return NotFound();
        }

        return View(new PagamentoViewModel
        {
            Id = cartaoEmprestado.Id,
            Descricao = $"{cartaoEmprestado.ClienteNome} - {cartaoEmprestado.CartaoNome}",
            ValorTotal = cartaoEmprestado.ValorUtilizado,
            ValorPagoAtual = cartaoEmprestado.ValorPago,
            ValorRestante = cartaoEmprestado.ValorRestante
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

        await _cartaoEmprestadoService.RegistrarPagamentoAsync(viewModel.Id, viewModel.ValorPagamento);
        TempData["MensagemSucesso"] = "Pagamento registrado com sucesso.";
        return RedirectToAction(nameof(Details), new { id = viewModel.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Inativar(int id)
    {
        await _cartaoEmprestadoService.InativarAsync(id);
        TempData["MensagemSucesso"] = "Cartao emprestado inativado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    private async Task CarregarListasAsync(int? clienteId = null, int? cartaoId = null)
    {
        var clientes = await _clienteService.ObterAtivosAsync();
        var cartoes = await _cartaoService.ObterAtivosAsync();
        ViewBag.Clientes = new SelectList(clientes, "Id", "Nome", clienteId);
        ViewBag.Cartoes = new SelectList(cartoes, "Id", "NomeCartao", cartaoId);
    }
}
