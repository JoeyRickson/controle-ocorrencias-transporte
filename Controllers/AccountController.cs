using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransporteOcorrencias.Data;
using TransporteOcorrencias.Models;

namespace TransporteOcorrencias.Controllers;

public class AccountController : Controller
{
    private readonly ApplicationDbContext _db;

    public AccountController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string email, string senha)
    {
        var usuario = await _db.Users.FirstOrDefaultAsync(x => x.Email == email);

        if (usuario == null)
        {
            ViewBag.Erro = "Usuário não encontrado.";
            return View();
        }

        HttpContext.Session.SetString("UsuarioId", usuario.Id);
        HttpContext.Session.SetString("UsuarioNome", usuario.NomeCompleto ?? usuario.Email ?? "Usuário Demo");
        HttpContext.Session.SetString("UsuarioPerfil", usuario.Perfil ?? "Visualizador");

        return RedirectToAction("Index", "Dashboard");
    }

    // NOVA TELA DE AUTORIZAÇÃO
    [HttpGet]
    public IActionResult AutorizarRegistro()
    {
        return View();
    }

    [HttpPost]
    public IActionResult AutorizarRegistro(string emailAdmin, string senhaAdmin)
    {
        if (emailAdmin == "admin@empresa.com" && senhaAdmin == "123456")
        {
            HttpContext.Session.SetString("RegistroAutorizado", "SIM");
            return RedirectToAction("Registrar", "Account");
        }

        ViewBag.Erro = "Apenas administrador pode liberar cadastro.";
        return View();
    }

    [HttpGet]
    public IActionResult Registrar()
    {
        var autorizado = HttpContext.Session.GetString("RegistroAutorizado");

        if (autorizado != "SIM")
        {
            return RedirectToAction("AutorizarRegistro", "Account");
        }

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Registrar(string nome, string email, string senha, string perfil)
    {
        var autorizado = HttpContext.Session.GetString("RegistroAutorizado");

        if (autorizado != "SIM")
        {
            return RedirectToAction("AutorizarRegistro", "Account");
        }

        var existe = await _db.Users.AnyAsync(x => x.Email == email);

        if (existe)
        {
            ViewBag.Erro = "Já existe usuário com este e-mail.";
            return View();
        }

        var usuario = new ApplicationUser
        {
            Id = Guid.NewGuid().ToString(),
            NomeCompleto = nome,
            Email = email,
            UserName = email,
            EmailConfirmed = true,
            Perfil = perfil
        };

        _db.Users.Add(usuario);
        await _db.SaveChangesAsync();

        HttpContext.Session.Remove("RegistroAutorizado");

        return RedirectToAction("Login", "Account");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login", "Account");
    }

    public IActionResult AccessDenied()
    {
        return Content("Acesso negado.");
    }
}