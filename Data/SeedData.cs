using Microsoft.AspNetCore.Identity;
using TransporteOcorrencias.Models;

namespace TransporteOcorrencias.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var db = services.GetRequiredService<ApplicationDbContext>();

        /*foreach (var role in new[] { "Administrador", "Responsavel", "Visualizador" })
            if (!await roleManager.RoleExistsAsync(role)) await roleManager.CreateAsync(new IdentityRole(role));*/

       /* await CreateUser(userManager, "admin@empresa.com", "Admin Sistema", "Administrador");
        var resp = await CreateUser(userManager, "responsavel@empresa.com", "Responsável Transporte", "Responsavel");
        await CreateUser(userManager, "visualizador@empresa.com", "Visualizador Gestão", "Visualizador");*/
        var resp = new ApplicationUser
        {
            Id = Guid.NewGuid().ToString(),
            NomeCompleto = "Responsável Demo",
            Email = "demo@empresa.com",
            UserName = "demo@empresa.com"
        };

        db.Users.Add(resp);
        await db.SaveChangesAsync();

        if (!db.Ocorrencias.Any())
        {
            db.Ocorrencias.AddRange(
                new Ocorrencia { Codigo = "OT-0001", DataOcorrencia = DateTime.Today.AddDays(-2), Transportadora = "TransLog", AreaImpactada = "Produção", TipoProblema = "Atraso de coleta", DescricaoProblema = "Caminhão atrasou coleta de peças críticas.", ImpactoCausado = "Risco de parada de linha.", HouveParadaLinha = false, ParadaLinhaEvitada = true, Prioridade = Prioridade.Critica, ResponsavelId = resp.Id, PrazoResposta = DateTime.Today.AddDays(-1), Status = StatusOcorrencia.Aberta, CriadoPorId = resp.Id },
                new Ocorrencia { Codigo = "OT-0002", DataOcorrencia = DateTime.Today.AddDays(-5), Transportadora = "Rápido Norte", AreaImpactada = "Almoxarifado", TipoProblema = "Documento divergente", DescricaoProblema = "CT-e divergente do pedido.", ImpactoCausado = "Atraso no recebimento.", HouveParadaLinha = false, Prioridade = Prioridade.Media, ResponsavelId = resp.Id, PrazoResposta = DateTime.Today.AddDays(1), Status = StatusOcorrencia.EmAndamento, CriadoPorId = resp.Id }
            );
            await db.SaveChangesAsync();
        }
    }
    private static async Task<ApplicationUser> CreateUser(UserManager<ApplicationUser> userManager, string email, string nome, string role)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new ApplicationUser { UserName = email, Email = email, NomeCompleto = nome, EmailConfirmed = true };
            await userManager.CreateAsync(user, "123456");
        }
        if (!await userManager.IsInRoleAsync(user, role)) await userManager.AddToRoleAsync(user, role);
        return user;
    }
}
