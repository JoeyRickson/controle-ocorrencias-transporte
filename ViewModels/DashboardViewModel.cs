using TransporteOcorrencias.Models;
namespace TransporteOcorrencias.ViewModels;
public class DashboardViewModel
{
    public int TotalAbertas { get; set; }
    public int TotalResolvidas { get; set; }
    public int TotalAtrasadas { get; set; }
    public int ParadasLinha { get; set; }
    public int ParadasEvitadas { get; set; }
    public double TempoMedioResolucaoHoras { get; set; }
    public List<Ocorrencia> Criticas { get; set; } = new();
    public Dictionary<string,int> PorTransportadora { get; set; } = new();
    public Dictionary<string,int> PorArea { get; set; } = new();
    public Dictionary<string,int> PorPrioridade { get; set; } = new();
}
