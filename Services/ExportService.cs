using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TransporteOcorrencias.Models;

namespace TransporteOcorrencias.Services;

public class ExportService
{
    public byte[] Excel(IEnumerable<Ocorrencia> dados)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Ocorrencias");
        ws.Cell(1,1).InsertTable(dados.Select(x => new { x.Codigo, x.DataOcorrencia, x.Transportadora, x.AreaImpactada, x.TipoProblema, x.Prioridade, x.Status, Responsavel = x.Responsavel!.NomeCompleto, x.PrazoResposta, x.HouveParadaLinha }));
        using var ms = new MemoryStream(); wb.SaveAs(ms); return ms.ToArray();
    }
    public byte[] Pdf(IEnumerable<Ocorrencia> dados)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        return Document.Create(c => c.Page(p => { p.Margin(30); p.Content().Column(col => { col.Item().Text("Relatório de Ocorrências de Transporte").FontSize(18).Bold(); foreach (var x in dados) col.Item().Text($"{x.Codigo} | {x.Transportadora} | {x.AreaImpactada} | {x.Prioridade} | {x.Status} | Prazo: {x.PrazoResposta:dd/MM/yyyy}"); }); })).GeneratePdf();
    }
}
