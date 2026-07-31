using Microsoft.EntityFrameworkCore;
using Formatura.Api.Models;

namespace Formatura.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Empresa> Empresas => Set<Empresa>();
    public DbSet<Turma> Turmas => Set<Turma>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<RelatorioVendaMensal> RelatorioVendasMensais => Set<RelatorioVendaMensal>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
            modelBuilder.Entity<Turma>()
        .HasOne(t => t.Empresa)
        .WithMany(e => e.Turmas)
        .HasForeignKey(t => t.IdEmpresa);


        modelBuilder.Entity<Pedido>()
            .HasOne(p => p.Turma)
            .WithMany(t => t.Pedidos)
            .HasForeignKey(p => p.IdTurma);


        modelBuilder.Entity<RelatorioVendaMensal>()
            .HasKey(x => new
            {
                x.IdEmpresa,
                x.MesReferencia
            });


        modelBuilder.Entity<Pedido>()
            .Property(x => x.Valor)
            .HasPrecision(10,2);


        modelBuilder.Entity<RelatorioVendaMensal>()
            .Property(x => x.ReceitaTotal)
            .HasPrecision(10,2);
        
        base.OnModelCreating(modelBuilder);
    }
}