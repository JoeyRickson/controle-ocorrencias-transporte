using System.ComponentModel.DataAnnotations;

namespace TransporteOcorrencias.Models;

public class Ocorrencia
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    public string Codigo { get; set; } = string.Empty;

    [Required]
    public DateTime DataOcorrencia { get; set; } = DateTime.Today;

    [Required, StringLength(120)]
    public string Transportadora { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string AreaImpactada { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string TipoProblema { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string DescricaoProblema { get; set; } = string.Empty;

    [Required, StringLength(1000)]
    public string ImpactoCausado { get; set; } = string.Empty;

    public bool HouveParadaLinha { get; set; }
    public bool ParadaLinhaEvitada { get; set; }

    [Required]
    public Prioridade Prioridade { get; set; } = Prioridade.Media;

    [Required]
    public string ResponsavelId { get; set; } = string.Empty;
    public ApplicationUser? Responsavel { get; set; }

    [Required]
    public DateTime PrazoResposta { get; set; } = DateTime.Today.AddDays(1);

    [Required]
    public StatusOcorrencia Status { get; set; } = StatusOcorrencia.Aberta;

    public string? PlanoAcao { get; set; }
    public string? CausaRaiz { get; set; }
    public string? AcaoCorretiva { get; set; }
    public DateTime? DataConclusao { get; set; }

    public DateTime CriadoEm { get; set; } = DateTime.Now;
    public string CriadoPorId { get; set; } = string.Empty;
    public ApplicationUser? CriadoPor { get; set; }

    public ICollection<ComentarioOcorrencia> Comentarios { get; set; } = new List<ComentarioOcorrencia>();
    public ICollection<HistoricoOcorrencia> Historicos { get; set; } = new List<HistoricoOcorrencia>();
    public ICollection<AnexoOcorrencia> Anexos { get; set; } = new List<AnexoOcorrencia>();
}
