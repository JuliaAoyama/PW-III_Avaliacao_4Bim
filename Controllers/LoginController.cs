using BrincaSpace.Models;
using BrincaSpace.Repository;
using BrincaSpace.Services;
using Microsoft.AspNetCore.Mvc;

namespace BrincaSpace.Controllers;

public class LoginController : Controller
{
    private readonly IUsuarioRepository usuarios;
    private readonly IPasswordHasher hasher;

    public LoginController(IUsuarioRepository repository, IPasswordHasher passwordHasher)
    {
        usuarios = repository;
        hasher = passwordHasher;
    }

    [HttpGet]
    public IActionResult Index()
    {
        if (HttpContext.Session.GetInt32("UsuarioId") != null)
            return RedirectToAction("Index", "Home");
        return View(new Login());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Entrar(Login login)
    {
        if (!ModelState.IsValid) return View("Index", login);

        var usuario = usuarios.BuscarPorEmail(login.Email.Trim().ToLowerInvariant());

        if (usuario == null || !hasher.Verify(login.Senha, usuario.Senha))
        {
            ViewBag.MensagemLogin = "E-mail ou senha incorretos.";
            return View("Index", login);
        }

        HttpContext.Session.SetInt32("UsuarioId", usuario.Id);
        HttpContext.Session.SetString("UsuarioNome", usuario.Nome);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Cadastro() => View(new Cadastro());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cadastro(Cadastro cadastro)
    {
        if (!ModelState.IsValid) return View(cadastro);

        string email = cadastro.Email.Trim().ToLowerInvariant();
        if (usuarios.EmailExistente(email))
        {
            ModelState.AddModelError(nameof(cadastro.Email), "Este e-mail já está cadastrado.");
            return View(cadastro);
        }

        usuarios.Adicionar(new Usuario
        {
            Nome = cadastro.Nome.Trim(),
            Email = email,
            Senha = hasher.Hash(cadastro.Senha),
            DataCadastro = DateTime.Now
        });

        var novoUsuario = usuarios.BuscarPorEmail(email)!;
        HttpContext.Session.SetInt32("UsuarioId", novoUsuario.Id);
        HttpContext.Session.SetString("UsuarioNome", novoUsuario.Nome);
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Sair()
    {
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Index));
    }
}
