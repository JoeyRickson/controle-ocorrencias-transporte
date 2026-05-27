namespace TransporteOcorrencias.Models;

public class AnexoOcorrencia
{
    public int Id { get; set; }
    public int OcorrenciaId { get; set; }
    public Ocorrencia? Ocorrencia { get; set; }
    public string NomeArquivo { get; set; } = string.Empty;
    public string CaminhoArquivo { get; set; } = string.Empty;
    public DateTime EnviadoEm { get; set; } = DateTime.Now;
}
