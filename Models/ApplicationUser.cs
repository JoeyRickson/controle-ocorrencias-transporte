using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace TransporteOcorrencias.Models;

public class ApplicationUser : IdentityUser
{
    [Required, StringLength(120)]
    public string NomeCompleto { get; set; } = string.Empty;

    public string Perfil { get; set; } = "Visualizador";
}