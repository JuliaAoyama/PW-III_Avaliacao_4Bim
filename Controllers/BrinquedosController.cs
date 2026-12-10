using BrincaSpace.Filters;
using BrincaSpace.Models;
using BrincaSpace.Repository;
using Microsoft.AspNetCore.Mvc;

namespace BrincaSpace.Controllers;

[UsuarioLogado]
public class BrinquedosController : Controller
{
    private readonly IBrinquedoRepository brinquedos;
    private readonly IWebHostEnvironment environment;

    public BrinquedosController(IBrinquedoRepository repository, IWebHostEnvironment env)
    {
        brinquedos = repository;
        environment = env;
    }

    private int UsuarioId => HttpContext.Session.GetInt32("UsuarioId")!.Value;

    [HttpGet]
    public IActionResult Criar() => View("CadastrarBrinquedo", new BrinquedoForm());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(BrinquedoForm form)
    {
        if (!ModelState.IsValid) return View("CadastrarBrinquedo", form);

        string? imagem = await SalvarImagem(form.Imagem);
        if (form.Imagem != null && imagem == null)
        {
            ModelState.AddModelError(nameof(form.Imagem), "Envie uma imagem JPG, PNG ou WEBP de até 5 MB.");
            return View("CadastrarBrinquedo", form);
        }

        brinquedos.Adicionar(new Brinquedo
        {
            Nome = form.Nome.Trim(),
            Marca = form.Marca.Trim(),
            Categoria = form.Categoria.Trim(),
            DataCadastroBrinquedo = form.DataCadastroBrinquedo,
            Avaliacao = form.Avaliacao,
            Descricao = form.Descricao?.Trim(),
            Imagem = imagem,
            UsuarioId = UsuarioId
        });

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Editar(int id)
    {
        var brinquedo = brinquedos.BuscarPorId(id, UsuarioId);
        if (brinquedo == null) return NotFound();

        return View("EditarBrinquedo", new BrinquedoForm
        {
            Nome = brinquedo.Nome,
            Marca = brinquedo.Marca,
            Categoria = brinquedo.Categoria,
            DataCadastroBrinquedo = brinquedo.DataCadastroBrinquedo,
            Avaliacao = brinquedo.Avaliacao,
            Descricao = brinquedo.Descricao
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, BrinquedoForm form)
    {
        var brinquedo = brinquedos.BuscarPorId(id, UsuarioId);
        if (brinquedo == null) return NotFound();
        if (!ModelState.IsValid) return View("EditarBrinquedo", form);

        brinquedo.Nome = form.Nome.Trim();
        brinquedo.Marca = form.Marca.Trim();
        brinquedo.Categoria = form.Categoria.Trim();
        brinquedo.DataCadastroBrinquedo = form.DataCadastroBrinquedo;
        brinquedo.Avaliacao = form.Avaliacao;
        brinquedo.Descricao = form.Descricao?.Trim();

        if (form.Imagem != null)
        {
            string? novaImagem = await SalvarImagem(form.Imagem);
            if (novaImagem == null)
            {
                ModelState.AddModelError(nameof(form.Imagem), "Imagem inválida ou maior que 5 MB.");
                return View("EditarBrinquedo", form);
            }
            ExcluirImagem(brinquedo.Imagem);
            brinquedo.Imagem = novaImagem;
        }

        brinquedos.Atualizar(brinquedo);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Remover(int id)
    {
        var brinquedo = brinquedos.BuscarPorId(id, UsuarioId);
        if (brinquedo == null) return NotFound();
        return View("RemoverBrinquedo", brinquedo);
    }

    [HttpPost, ActionName("Remover")]
    [ValidateAntiForgeryToken]
    public IActionResult ConfirmarExclusao(int id)
    {
        var brinquedo = brinquedos.BuscarPorId(id, UsuarioId);
        if (brinquedo == null) return NotFound();

        ExcluirImagem(brinquedo.Imagem);
        brinquedos.Excluir(brinquedo);
        return RedirectToAction("Index", "Home");
    }

    private async Task<string?> SalvarImagem(IFormFile? arquivo)
    {
        if (arquivo == null || arquivo.Length == 0) return null;
        string[] tipos = { "image/jpeg", "image/png", "image/webp" };
        if (!tipos.Contains(arquivo.ContentType) || arquivo.Length > 5 * 1024 * 1024)
            return null;

        string extensao = Path.GetExtension(arquivo.FileName).ToLowerInvariant();
        if (!new[] { ".jpg", ".jpeg", ".png", ".webp" }.Contains(extensao))
            return null;

        string pasta = Path.Combine(environment.WebRootPath, "uploads");
        Directory.CreateDirectory(pasta);
        string nome = $"{Guid.NewGuid()}{extensao}";
        await using var stream = new FileStream(Path.Combine(pasta, nome), FileMode.Create);
        await arquivo.CopyToAsync(stream);
        return nome;
    }

    private void ExcluirImagem(string? nome)
    {
        if (string.IsNullOrWhiteSpace(nome)) return;
        string caminho = Path.Combine(environment.WebRootPath, "uploads", nome);
        if (System.IO.File.Exists(caminho)) System.IO.File.Delete(caminho);
    }
}
