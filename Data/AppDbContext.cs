using Microsoft.EntityFrameworkCore;
using SistemaVendas.Models;

namespace SistemaVendas.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Loja> Lojas { get; set; }
        public DbSet<UsuarioLoja> UsuarioLojas { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<PedidoItem> PedidoItens { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuração da tabela Usuario
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("usuarios");

                entity.HasKey(u => u.Id);

                entity.Property(u => u.Nome)
                      .IsRequired()
                      .HasMaxLength(150);

                entity.Property(u => u.Email)
                      .IsRequired()
                      .HasMaxLength(150);

                entity.Property(u => u.SenhaHash)
                      .IsRequired();

                entity.Property(u => u.Tipo)
                      .IsRequired();
            });

            // Configuração da tabela Cliente
            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.ToTable("clientes");

                entity.HasKey(c => c.Id);

                entity.Property(c => c.Nome)
                      .IsRequired();

                entity.Property(c => c.Email)
                      .IsRequired();

                entity.Property(c => c.Cidade)
                      .IsRequired();

                entity.Property(c => c.Bairro)
                      .IsRequired();
            });
            modelBuilder.Entity<UsuarioLoja>()
                .HasOne(ul => ul.Usuario)
                .WithMany()
                .HasForeignKey(ul => ul.UsuarioId);
            
            modelBuilder.Entity<UsuarioLoja>()
                .HasOne(ul => ul.Loja)
                .WithMany()
                .HasForeignKey(ul => ul.LojaId);
        }
    }
}