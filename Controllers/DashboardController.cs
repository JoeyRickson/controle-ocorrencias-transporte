using Microsoft.AspNetCore.Mvc;
using TransporteOcorrencias.Services;

namespace TransporteOcorrencias.Controllers;

public class DashboardController : Controller
{
    private readonly DashboardService _dashboard;
    private readonly OcorrenciaService _ocorrencias;

    public DashboardController(DashboardService dashboard, OcorrenciaService ocorrencias)
    {
        _dashboard = dashboard;
        _ocorrencias = ocorrencias;
    }

    public async Task<IActionResult> Index()
    {
        await _ocorrencias.AtualizarAtrasosAsync();
        return View(await _dashboard.ObterAsync());
    }
}