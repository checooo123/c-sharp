using Microsoft.EntityFrameworkCore;
using SistemaGestaoComercial.Domain.Entities;

namespace SistemaGestaoComercial.Data.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Funcionario> Funcionarios { get; set; }
        public DbSet<Fornecedor> Fornecedores { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<ItemPedido> ItensPedido { get; set; }
        public DbSet<MovimentacaoEstoque> MovimentacoesEstoque { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Cliente
            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.ToTable("CLIENTES");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("ID").ValueGeneratedOnAdd();
                entity.Property(e => e.Nome).HasColumnName("NOME").IsRequired();
                entity.Property(e => e.CpfCnpj).HasColumnName("CPF_CNPJ").IsRequired();
                entity.HasIndex(e => e.CpfCnpj).IsUnique();
                entity.Property(e => e.Email).HasColumnName("EMAIL");
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // Produto
            modelBuilder.Entity<Produto>(entity =>
            {
                entity.ToTable("PRODUTOS");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("ID").ValueGeneratedOnAdd();
                entity.Property(e => e.Sku).HasColumnName("SKU").IsRequired();
                entity.HasIndex(e => e.Sku).IsUnique();
                entity.Property(e => e.Nome).HasColumnName("NOME").IsRequired();
                entity.Property(e => e.PrecoVenda).HasColumnType("decimal(10,2)");
                entity.Property(e => e.PrecoCompra).HasColumnType("decimal(10,2)");
            });

            // Usuario
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("USUARIOS");
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // Seed inicial de usuário admin
            modelBuilder.Entity<Usuario>().HasData(
                new Usuario
                {
                    Id = 1,
                    Email = "admin@sistema.com",
                    Senha = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    Nome = "Administrador",
                    Perfil = "Admin",
                    Ativo = true
                }
            );

            base.OnModelCreating(modelBuilder);
        }
    }
}