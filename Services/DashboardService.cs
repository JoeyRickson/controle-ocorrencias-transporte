using Microsoft.EntityFrameworkCore;
using TransporteOcorrencias.Data;
using TransporteOcorrencias.Models;
using TransporteOcorrencias.ViewModels;

namespace TransporteOcorrencias.Services;

public class DashboardService
{
    private readonly ApplicationDbContext _db;

    public DashboardService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<DashboardViewModel> ObterAsync()
    {
        var ocorrencias = await _db.Ocorrencias
            .AsNoTracking()
            .ToListAsync();

        var resolvidas = ocorrencias
            .Where(x => x.Status == StatusOcorrencia.Resolvida && x.DataConclusao != null)
            .ToList();

        return new DashboardViewModel
        {
            TotalAbertas = ocorrencias.Count(x =>
                x.Status != StatusOcorrencia.Resolvida &&
                x.Status != StatusOcorrencia.Cancelada),

            TotalResolvidas = ocorrencias.Count(x =>
                x.Status == StatusOcorrencia.Resolvida),

            TotalAtrasadas = ocorrencias.Count(x =>
                x.Status == StatusOcorrencia.Atrasada),

            ParadasLinha = ocorrencias.Count(x =>
                x.HouveParadaLinha),

            ParadasEvitadas = ocorrencias.Count(x =>
                x.ParadaLinhaEvitada),

            Criticas = ocorrencias
                .Where(x => x.Prioridade == Prioridade.Critica)
                .OrderBy(x => x.PrazoResposta)
                .Take(10)
                .ToList(),

            PorTransportadora = ocorrencias
                .GroupBy(x => x.Transportadora)
                .ToDictionary(g => g.Key, g => g.Count()),

            PorArea = ocorrencias
                .GroupBy(x => x.AreaImpactada)
                .ToDictionary(g => g.Key, g => g.Count()),

            PorPrioridade = ocorrencias
                .GroupBy(x => x.Prioridade.ToString())
                .ToDictionary(g => g.Key, g => g.Count()),

            TempoMedioResolucaoHoras = resolvidas.Any()
                ? resolvidas.Average(x => (x.DataConclusao!.Value - x.DataOcorrencia).TotalHours)
                : 0
        };
    }
}