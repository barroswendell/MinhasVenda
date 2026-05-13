using Microsoft.AspNetCore.Mvc;
using MinhasVenda.Application.Interfaces;
using MinhasVenda.Application.ViewModels;

namespace MinhasVenda.Web.Controllers;

public class CartaoController : Controller
{
    private readonly ICartaoService _cartaoService;

    public CartaoController(ICartaoService cartaoService)
    {
        _cartaoService = cartaoService;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _cartaoService.ObterAtivosAsync());
    }

    public IActionResult Create()
    {
        return View(new CartaoViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CartaoViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        await _cartaoService.CriarAsync(viewModel);
        TempData["MensagemSucesso"] = "Cartao cadastrado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var cartao = await _cartaoService.ObterPorIdAsync(id);
        return cartao is null ? NotFound() : View(cartao);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CartaoViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        await _cartaoService.AtualizarAsync(viewModel);
        TempData["MensagemSucesso"] = "Cartao atualizado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var cartao = await _cartaoService.ObterPorIdAsync(id);
        return cartao is null ? NotFound() : View(cartao);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Inativar(int id)
    {
        await _cartaoService.InativarAsync(id);
        TempData["MensagemSucesso"] = "Cartao inativado com sucesso.";
        return RedirectToAction(nameof(Index));
    }
}
