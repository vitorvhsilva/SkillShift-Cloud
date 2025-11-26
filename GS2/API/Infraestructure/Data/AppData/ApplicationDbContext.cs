using API.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Infraestructure.Data.AppData;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    { }

    public DbSet<Trilha> Trilhas { get; set; }
    public DbSet<ConteudoTrilha> ConteudosTrilha { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Trilha>(entity =>
        {
            entity.ToTable("TB_TRILHA");

            entity.HasKey(e => e.IdTrilha)
                  .HasName("TB_TRILHA_ID_TRILHA_PK");

            entity.Property(e => e.IdTrilha).HasColumnName("ID_TRILHA");
            entity.Property(e => e.NomeTrilha).HasColumnName("NOME_TRILHA");
            entity.Property(e => e.QuantidadeConteudoTrilha).HasColumnName("QUANTIDADE_CONTEUDO_TRILHA");
        });

        modelBuilder.Entity<ConteudoTrilha>(entity =>
        {
            entity.ToTable("TB_CONTEUDO_TRILHA");

            entity.HasKey(e => e.IdConteudoTrilha)
                  .HasName("TB_CONTEUDO_TRILHA_ID_CONTEUDO_TRILHA_PK");

            entity.Property(e => e.IdConteudoTrilha).HasColumnName("ID_CONTEUDO_TRILHA");
            entity.Property(e => e.NomeConteudoTrilha).HasColumnName("NOME_CONTEUDO_TRILHA");
            entity.Property(e => e.TipoConteudoTrilha).HasColumnName("TIPO_CONTEUDO_TRILHA");
            entity.Property(e => e.TextoConteudoTrilha).HasColumnName("TEXTO_CONTEUDO_TRILHA");
            entity.Property(e => e.IdTrilha).HasColumnName("ID_TRILHA");
        });
    }
}
