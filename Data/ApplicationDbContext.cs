using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TransporteOcorrencias.Models;

namespace TransporteOcorrencias.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Ocorrencia> Ocorrencias => Set<Ocorrencia>();
    public DbSet<ComentarioOcorrencia> ComentariosOcorrencia => Set<ComentarioOcorrencia>();
    public DbSet<HistoricoOcorrencia> HistoricosOcorrencia => Set<HistoricoOcorrencia>();
    public DbSet<AnexoOcorrencia> AnexosOcorrencia => Set<AnexoOcorrencia>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Ocorrencia>().HasIndex(x => x.Codigo).IsUnique();
        builder.Entity<Ocorrencia>()
            .HasOne(x => x.Responsavel)
            .WithMany()
            .HasForeignKey(x => x.ResponsavelId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
