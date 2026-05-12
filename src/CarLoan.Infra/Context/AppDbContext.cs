using CarLoan.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarLoan.Infra.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Veiculo> Veiculos { get; set; }
    public DbSet<Emprestimo> Emprestimos { get; set; }
    public DbSet<Pagamento> Pagamentos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);


        //  RELACIONAMENTOS


        modelBuilder.Entity<Emprestimo>()
            .HasOne(e => e.Cliente)
            .WithMany(c => c.Emprestimos)
            .HasForeignKey(e => e.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Emprestimo>()
            .HasOne(e => e.Veiculo)
            .WithMany(v => v.Emprestimos)
            .HasForeignKey(e => e.VeiculoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Pagamento>()
            .HasOne(p => p.Emprestimo)
            .WithMany(e => e.Pagamentos)
            .HasForeignKey(p => p.EmprestimoId)
            .OnDelete(DeleteBehavior.Restrict);


        //  ÍNDICES ÚNICOS


        modelBuilder.Entity<Cliente>()
            .HasIndex(c => c.Cpf)
            .IsUnique();

        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Veiculo>()
            .HasIndex(v => v.Placa)
            .IsUnique();


        //  DECIMAL PRECISION

        modelBuilder.Entity<Veiculo>()
            .Property(v => v.ValorDiaria).
            HasPrecision(10, 2);

        modelBuilder.Entity<Emprestimo>()
            .Property(e => e.ValorDiaria)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Emprestimo>()
            .Property(e => e.ValorTotal)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Pagamento>()
            .Property(p => p.Valor)
            .HasPrecision(10, 2);


        // ENUM COMO STRING

        modelBuilder.Entity<Veiculo>()
            .Property(v => v.Status)
            .HasConversion<string>();

        modelBuilder.Entity<Emprestimo>()
            .Property(e => e.Status)
            .HasConversion<string>();


        // TAMANHO DE CAMPOS

        modelBuilder.Entity<Cliente>()
            .Property(c => c.Nome)
            .HasMaxLength(150)
            .IsRequired();

        modelBuilder.Entity<Cliente>()
            .Property(c => c.Cpf)
            .HasMaxLength(11)
            .IsRequired();

        modelBuilder.Entity<Cliente>()
            .Property(c => c.Email)
            .HasMaxLength(150)
            .IsRequired();

        modelBuilder.Entity<Veiculo>()
            .Property(v => v.Placa)
            .HasMaxLength(7)
            .IsRequired();

        modelBuilder.Entity<Usuario>()
            .Property(u => u.Email)
            .HasMaxLength(150)
            .IsRequired();
    }
}