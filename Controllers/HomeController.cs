using BrincaSpace.Filters;
using BrincaSpace.Models;
using BrincaSpace.Repository;
using Microsoft.AspNetCore.Mvc;

namespace BrincaSpace.Controllers;

[UsuarioLogado]
public class HomeController : Controller
{
    private readonly IUsuarioRepository usuarios;
    private readonly IBrinquedoRepository brinquedos;

    public HomeController(IUsuarioRepository usuarioRepository, IBrinquedoRepository brinquedoRepository)
    {
        usuarios = usuarioRepository;
        brinquedos = brinquedoRepository;
    }

    public IActionResult Index()
    {
        int usuarioId = HttpContext.Session.GetInt32("UsuarioId")!.Value;
        ViewBag.NomeUsuario = HttpContext.Session.GetString("UsuarioNome");
        List<Brinquedo> minhaColecao = brinquedos.ListarPorUsuario(usuarioId);
        return View(minhaColecao);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();
}
