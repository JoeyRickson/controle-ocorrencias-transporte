using System.ComponentModel.DataAnnotations;

namespace TransporteOcorrencias.Models;

public class ComentarioOcorrencia
{
    public int Id { get; set; }
    public int OcorrenciaId { get; set; }
    public Ocorrencia? Ocorrencia { get; set; }
    [Required, StringLength(2000)] public string Texto { get; set; } = string.Empty;
    public DateTime CriadoEm { get; set; } = DateTime.Now;
    public string UsuarioId { get; set; } = string.Empty;
    public ApplicationUser? Usuario { get; set; }
}
