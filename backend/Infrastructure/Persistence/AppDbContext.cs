using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Prescricao> Prescricoes => Set<Prescricao>();
    public DbSet<Paciente> Pacientes => Set<Paciente>();
    public DbSet<Profissional> Profissionais => Set<Profissional>();
    public DbSet<Medicamento> Medicamentos => Set<Medicamento>();
    public DbSet<PrescricaoMedicamento> PrescricoesMedicamentos => Set<PrescricaoMedicamento>();
    public DbSet<MedicamentoFavorito> MedicamentosFavoritos => Set<MedicamentoFavorito>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Prescricao
        modelBuilder.Entity<Prescricao>(entity =>
        {
            entity.ToTable("prescricoes");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Id).HasColumnName("id");
            entity.Property(p => p.TipoReceita).HasColumnName("tipo_receita");
            entity.Property(p => p.Data).HasColumnName("data");
            entity.Property(p => p.PacienteId).HasColumnName("paciente_id");
            entity.Property(p => p.ProfissionalId).HasColumnName("profissional_id");
            entity.HasOne(p => p.Paciente)
                  .WithMany(pa => pa.Prescricoes)
                  .HasForeignKey(p => p.PacienteId);
            entity.HasOne(p => p.Profissional)
                  .WithMany(pr => pr.Prescricoes)
                  .HasForeignKey(p => p.ProfissionalId);
        });

        // Paciente
        modelBuilder.Entity<Paciente>(entity =>
        {
            entity.ToTable("pacientes");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Id).HasColumnName("id");
            entity.Property(p => p.Nome).HasColumnName("nome");
            entity.Property(p => p.DataNascimento).HasColumnName("data_nascimento");
            entity.Property(p => p.Sexo).HasColumnName("sexo");
            entity.Property(p => p.Endereco).HasColumnName("endereco");
            entity.Property(p => p.Telefone).HasColumnName("telefone");
        });

        // Profissional
        modelBuilder.Entity<Profissional>(entity =>
        {
            entity.ToTable("profissionais");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Id).HasColumnName("id");
            entity.Property(p => p.Nome).HasColumnName("nome");
            entity.Property(p => p.CRM).HasColumnName("crm");
            entity.Property(p => p.UF).HasColumnName("uf");
            entity.Property(p => p.CNES).HasColumnName("cnes");
        });

        // Medicamento
        modelBuilder.Entity<Medicamento>(entity =>
        {
            entity.ToTable("medicamentos");
            entity.HasKey(m => m.Id);
            entity.Property(m => m.Id).HasColumnName("id");
            entity.Property(m => m.Nome).HasColumnName("nome");
            entity.Property(m => m.PrincipioAtivo).HasColumnName("principio_ativo");
            entity.Property(m => m.FormaFarmaceutica).HasColumnName("forma_farmaceutica");
        });

        // PrescricaoMedicamento (tabela intermediária)
        modelBuilder.Entity<PrescricaoMedicamento>(entity =>
        {
            entity.ToTable("prescricoes_medicamentos");
            entity.HasKey(pm => new { pm.PrescricaoId, pm.MedicamentoId });
            entity.Property(pm => pm.PrescricaoId).HasColumnName("prescricao_id");
            entity.Property(pm => pm.MedicamentoId).HasColumnName("medicamento_id");
            entity.Property(pm => pm.Dose).HasColumnName("dose");
            entity.Property(pm => pm.UnidadeMedida).HasColumnName("unidade_medida");
            entity.Property(pm => pm.Frequencia).HasColumnName("frequencia");
            entity.Property(pm => pm.ViaAdministracao).HasColumnName("via_administracao");
            entity.Property(pm => pm.DataInicio).HasColumnName("data_inicio");
            entity.Property(pm => pm.DuracaoDias).HasColumnName("duracao_dias");
            entity.Property(pm => pm.UsoContinuo).HasColumnName("uso_continuo");
            entity.Property(pm => pm.Observacao).HasColumnName("observacao");
            entity.HasOne(pm => pm.Prescricao)
                  .WithMany(p => p.PrescricoesMedicamentos)
                  .HasForeignKey(pm => pm.PrescricaoId);
            entity.HasOne(pm => pm.Medicamento)
                  .WithMany(m => m.PrescricoesMedicamentos)
                  .HasForeignKey(pm => pm.MedicamentoId);
        });

        // MedicamentoFavorito (tabela intermediária)
        modelBuilder.Entity<MedicamentoFavorito>(entity =>
        {
            entity.ToTable("medicamentos_favoritos");
            entity.HasKey(mf => new { mf.ProfissionalId, mf.MedicamentoId });
            entity.Property(mf => mf.ProfissionalId).HasColumnName("profissional_id");
            entity.Property(mf => mf.MedicamentoId).HasColumnName("medicamento_id");
            entity.HasOne(mf => mf.Profissional)
                  .WithMany(p => p.MedicamentosFavoritos)
                  .HasForeignKey(mf => mf.ProfissionalId);
            entity.HasOne(mf => mf.Medicamento)
                  .WithMany(m => m.MedicamentosFavoritos)
                  .HasForeignKey(mf => mf.MedicamentoId);
        });

        base.OnModelCreating(modelBuilder);
    }
}
