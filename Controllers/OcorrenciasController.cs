using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TransporteOcorrencias.Data;
using TransporteOcorrencias.Models;
using TransporteOcorrencias.Services;
using Microsoft.AspNetCore.Http;

namespace TransporteOcorrencias.Controllers;

//[Authorize]
public class OcorrenciasController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly OcorrenciaService _service;
    private readonly ExportService _export;
    public OcorrenciasController(ApplicationDbContext db, UserManager<ApplicationUser> userManager, OcorrenciaService service, ExportService export) { _db = db; _userManager = userManager; _service = service; _export = export; }

    public async Task<IActionResult> Index(string? status, string? responsavelId)
    {
        await _service.AtualizarAtrasosAsync();
        var q = _service.Query();
        if (!User.IsInRole("Administrador") && User.IsInRole("Responsavel")) q = q.Where(x => x.ResponsavelId == _userManager.GetUserId(User));
        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<StatusOcorrencia>(status, out var st)) q = q.Where(x => x.Status == st);
        if (!string.IsNullOrWhiteSpace(responsavelId)) q = q.Where(x => x.ResponsavelId == responsavelId);
        return View(await q.OrderByDescending(x => x.DataOcorrencia).ToListAsync());
    }

    //[Authorize(Roles="Administrador,Responsavel")]
    public async Task<IActionResult> Create() { await CarregarResponsaveis(); return View(new Ocorrencia { Codigo = await ProximoCodigo() }); }

[HttpPost]
public async Task<IActionResult> Create(Ocorrencia model)
{
    var usuarioId = HttpContext.Session.GetString("UsuarioId");

    if (string.IsNullOrEmpty(usuarioId))
    {
        var usuarioDemo = await _db.Users.FirstOrDefaultAsync();
        usuarioId = usuarioDemo?.Id;
    }

    model.CriadoPorId = usuarioId ?? model.ResponsavelId;

    if (!ModelState.IsValid)
    {
        await CarregarResponsaveis();
        return View(model);
    }

    _db.Ocorrencias.Add(model);
    await _db.SaveChangesAsync();

    await _service.RegistrarHistoricoAsync(
        model.Id,
        "Ocorrência criada",
        model.CriadoPorId
    );

    return RedirectToAction(nameof(Index));
}

    public async Task<IActionResult> Details(int id)
    {
        var item = await _db.Ocorrencias.Include(x=>x.Responsavel).Include(x=>x.Comentarios).ThenInclude(x=>x.Usuario).Include(x=>x.Historicos).ThenInclude(x=>x.Usuario).FirstOrDefaultAsync(x=>x.Id==id);
        if (item == null) return NotFound();
        return View(item);
    }

    //[Authorize(Roles="Administrador,Responsavel")]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _db.Ocorrencias.FindAsync(id); if (item == null) return NotFound();
        if (!PodeEditar(item)) return Forbid();
        await CarregarResponsaveis(); return View(item);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, Ocorrencia model)
    {
        var item = await _db.Ocorrencias.AsNoTracking().FirstOrDefaultAsync(x=>x.Id==id); if (item == null) return NotFound();
        if (!PodeEditar(item)) return Forbid();
        if (!ModelState.IsValid) { await CarregarResponsaveis(); return View(model); }
        _db.Update(model); await _db.SaveChangesAsync();
        await _service.RegistrarHistoricoAsync(model.Id, "Ocorrência atualizada", _userManager.GetUserId(User)!);
        return RedirectToAction(nameof(Details), new { id });
    }

[HttpPost]
public async Task<IActionResult> Comentar(int ocorrenciaId, string texto)
{
    var item = await _db.Ocorrencias.FindAsync(ocorrenciaId);

    if (item == null)
        return RedirectToAction(nameof(Index));

    if (string.IsNullOrWhiteSpace(texto))
    {
        texto = "Tratativa registrada sem observação.";
    }

    var usuarioId = HttpContext.Session.GetString("UsuarioId");

    if (string.IsNullOrEmpty(usuarioId))
    {
        var usuarioDemo = await _db.Users.FirstOrDefaultAsync();

        if (usuarioDemo == null)
        {
            usuarioDemo = new ApplicationUser
            {
                Id = Guid.NewGuid().ToString(),
                NomeCompleto = "Usuário Demo",
                Email = "demo@empresa.com",
                UserName = "demo@empresa.com",
                Perfil = "Administrador"
            };

            _db.Users.Add(usuarioDemo);
            await _db.SaveChangesAsync();
        }

        usuarioId = usuarioDemo.Id;
    }

    _db.ComentariosOcorrencia.Add(new ComentarioOcorrencia
    {
        OcorrenciaId = ocorrenciaId,
        Texto = texto,
        UsuarioId = usuarioId
    });

    await _db.SaveChangesAsync();

    await _service.RegistrarHistoricoAsync(
        ocorrenciaId,
        "Comentário/tratativa registrada",
        usuarioId
    );

    return RedirectToAction(nameof(Details), new { id = ocorrenciaId });
}
[HttpPost]
public async Task<IActionResult> Resolver(int id)
{
    var perfil = HttpContext.Session.GetString("UsuarioPerfil");

    if (perfil != "Administrador")
    {
        return RedirectToAction("AccessDenied", "Account");
    }

    var item = await _db.Ocorrencias.FindAsync(id);

    if (item == null)
    {
        return NotFound();
    }

    var usuarioId = HttpContext.Session.GetString("UsuarioId");

    item.Status = StatusOcorrencia.Resolvida;
    item.DataConclusao = DateTime.Now;

    await _db.SaveChangesAsync();

    await _service.RegistrarHistoricoAsync(
        item.Id,
        "Ocorrência resolvida/fechada",
        usuarioId ?? item.ResponsavelId,
        null,
        "Resolvida"
    );

    return RedirectToAction(nameof(Details), new { id = item.Id });
}

    //[Authorize(Roles="Administrador")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Ocorrencias.FindAsync(id); if (item == null) return NotFound();
        _db.Ocorrencias.Remove(item); await _db.SaveChangesAsync(); return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> ExportExcel()
    {
        var dados = await _service.Query().ToListAsync();
        return File(_export.Excel(dados), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ocorrencias.xlsx");
    }
    public async Task<IActionResult> ExportPdf()
    {
        var dados = await _service.Query().ToListAsync();
        return File(_export.Pdf(dados), "application/pdf", "ocorrencias.pdf");
    }

    //private bool PodeEditar(Ocorrencia item) => User.IsInRole("Administrador") || item.ResponsavelId == _userManager.GetUserId(User);
    private bool PodeEditar(Ocorrencia item) => true;
    // private async Task CarregarResponsaveis() => ViewBag.Responsaveis = new SelectList(await _userManager.GetUsersInRoleAsync("Responsavel"), "Id", "NomeCompleto");
    private async Task CarregarResponsaveis()
{
    ViewBag.Responsaveis = new SelectList(
        await _db.Users.ToListAsync(),
        "Id",
        "NomeCompleto"
    );
}
    private async Task<string> ProximoCodigo() => $"OT-{(await _db.Ocorrencias.CountAsync()+1):0000}";
}
