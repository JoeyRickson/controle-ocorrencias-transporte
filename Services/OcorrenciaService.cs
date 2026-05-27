using Microsoft.EntityFrameworkCore;
using TransporteOcorrencias.Data;
using TransporteOcorrencias.Models;

namespace TransporteOcorrencias.Services;

public class OcorrenciaService
{
    private readonly ApplicationDbContext _db;
    public OcorrenciaService(ApplicationDbContext db) => _db = db;

    public async Task AtualizarAtrasosAsync()
    {
        var vencidas = await _db.Ocorrencias
            .Where(x => x.PrazoResposta < DateTime.Now && x.Status != StatusOcorrencia.Resolvida && x.Status != StatusOcorrencia.Cancelada && x.Status != StatusOcorrencia.Atrasada)
            .ToListAsync();
        foreach (var item in vencidas)
        {
            item.Status = StatusOcorrencia.Atrasada;
            _db.HistoricosOcorrencia.Add(new HistoricoOcorrencia { OcorrenciaId = item.Id, Acao = "Status alterado automaticamente para Atrasada", ValorNovo = "Atrasada", UsuarioId = item.ResponsavelId });
        }
        await _db.SaveChangesAsync();
    }

    public IQueryable<Ocorrencia> Query() => _db.Ocorrencias.Include(x => x.Responsavel);

    public async Task RegistrarHistoricoAsync(int ocorrenciaId, string acao, string usuarioId, string? anterior = null, string? novo = null)
    {
        _db.HistoricosOcorrencia.Add(new HistoricoOcorrencia { OcorrenciaId = ocorrenciaId, Acao = acao, UsuarioId = usuarioId, ValorAnterior = anterior, ValorNovo = novo });
        await _db.SaveChangesAsync();
    }
}
