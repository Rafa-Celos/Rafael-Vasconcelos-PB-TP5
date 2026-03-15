using Microsoft.EntityFrameworkCore;
using Rafael_Vasconcelos_PB_TP5.Models;

namespace Rafael_Vasconcelos_PB_TP5.Data;

public class Contexto : DbContext
{
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Conta> Contas { get; set; }
    public DbSet<Transacao> Transacoes { get; set; }
    public DbSet<MetaBase> Metas { get; set; }
    public DbSet<Orcamento> Orcamentos { get; set; }
    public DbSet<Notificacao> Notificacoes { get; set; }
    public DbSet<Tag> Tags { get; set; }
    public DbSet<MetaOrcamento> MetasOrcamento { get; set; }
    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<TransacaoTag> TransacoesTags { get; set; }
    public DbSet<MetaPoupanca> MetasPoupanca { get; set; }


    public Contexto(DbContextOptions<Contexto> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TransacaoTag>()
            .HasKey(tt => new { tt.TransacaoId, tt.TagId });
        modelBuilder.Entity<Usuario>()
            .HasMany(u => u.Contas)
            .WithOne(c => c.Usuario)
            .HasForeignKey(c => c.UsuarioId);
        modelBuilder.Entity<Usuario>()
            .HasMany(u => u.Metas)
            .WithOne(m => m.Usuario)
            .HasForeignKey(m => m.UsuarioId);
        modelBuilder.Entity<Usuario>()
            .HasMany(t => t.Transacoes)
            .WithOne(t => t.Usuario)
            .HasForeignKey(t => t.UsuarioId);
        modelBuilder.Entity<Conta>()
            .HasMany(c => c.Transacoes)
            .WithOne(t => t.Conta)
            .HasForeignKey(t => t.ContaId);
        modelBuilder.Entity<Categoria>()
            .HasMany<MetaOrcamento>()
            .WithOne(m => m.CategoriaAlvo)
            .HasForeignKey(m => m.CategoriaAlvoId);
        modelBuilder.Entity<Categoria>()
            .HasMany<Orcamento>()
            .WithOne(o => o.Categoria)
            .HasForeignKey(o => o.CategoriaId);

        modelBuilder.Entity<TransacaoTag>()
            .HasOne(tt => tt.Transacao)
            .WithMany(t => t.Tags)
            .HasForeignKey(tt => tt.TransacaoId);
        modelBuilder.Entity<TransacaoTag>()
            .HasOne(tt => tt.Tag)
            .WithMany(t => t.Transacoes)
            .HasForeignKey(tt => tt.TagId);

        base.OnModelCreating(modelBuilder);
    }
}