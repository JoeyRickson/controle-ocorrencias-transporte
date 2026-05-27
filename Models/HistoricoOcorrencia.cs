namespace TransporteOcorrencias.Models;

public class HistoricoOcorrencia
{
    public int Id { get; set; }
    public int OcorrenciaId { get; set; }
    public Ocorrencia? Ocorrencia { get; set; }
    public string Acao { get; set; } = string.Empty;
    public string? ValorAnterior { get; set; }
    public string? ValorNovo { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.Now;
    public string UsuarioId { get; set; } = string.Empty;
    public ApplicationUser? Usuario { get; set; }
}
