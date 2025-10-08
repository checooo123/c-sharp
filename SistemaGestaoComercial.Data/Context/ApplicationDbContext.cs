using Microsoft.EntityFrameworkCore;
using SistemaGestaoComercial.Domain.Entities;
using BCrypt.Net;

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
            base.OnModelCreating(modelBuilder);

            // Cliente
            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.ToTable("CLIENTES");
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.CpfCnpj).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.Nome).IsRequired().HasMaxLength(100);
            });

            // Produto
            modelBuilder.Entity<Produto>(entity =>
            {
                entity.ToTable("PRODUTOS");
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Sku).IsUnique();
                entity.Property(e => e.Nome).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PrecoVenda).HasColumnType("decimal(18,2)");
                entity.Property(e => e.PrecoCompra).HasColumnType("decimal(18,2)");
                entity.HasOne(p => p.Fornecedor).WithMany(f => f.Produtos).HasForeignKey(p => p.FornecedorId);
            });

            // Fornecedor
            modelBuilder.Entity<Fornecedor>(entity =>
            {
                entity.ToTable("FORNECEDORES");
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Cnpj).IsUnique();
            });

            // Funcionario
            modelBuilder.Entity<Funcionario>(entity =>
            {
                entity.ToTable("FUNCIONARIOS");
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Cpf).IsUnique();
                entity.Property(e => e.Salario).HasColumnType("decimal(18,2)");
            });

            // Pedido
            modelBuilder.Entity<Pedido>(entity =>
            {
                entity.ToTable("PEDIDOS");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ValorTotal).HasColumnType("decimal(18,2)");
                entity.HasOne(p => p.Cliente).WithMany(c => c.Pedidos).HasForeignKey(p => p.ClienteId);
                entity.HasOne(p => p.Funcionario).WithMany(f => f.PedidosVendidos).HasForeignKey(p => p.FuncionarioId);
            });

            // ItemPedido
            modelBuilder.Entity<ItemPedido>(entity =>
            {
                entity.ToTable("ITENS_PEDIDO");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.PrecoUnitario).HasColumnType("decimal(18,2)");
                entity.HasOne(ip => ip.Pedido).WithMany(p => p.ItensPedido).HasForeignKey(ip => ip.PedidoId);
                entity.HasOne(ip => ip.Produto).WithMany(p => p.ItensPedido).HasForeignKey(ip => ip.ProdutoId);
            });

            // MovimentacaoEstoque
            modelBuilder.Entity<MovimentacaoEstoque>(entity =>
            {
                entity.ToTable("MOVIMENTACOES_ESTOQUE");
                entity.HasKey(e => e.Id);
                entity.HasOne(m => m.Produto).WithMany(p => p.Movimentacoes).HasForeignKey(m => m.ProdutoId);
            });

            // Usuario
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("USUARIOS");
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasData(
                    new Usuario
                    {
                        Id = 1,
                        Email = "admin@sistema.com",
                        Senha = BCrypt.HashPassword("Admin@123"),
                        Nome = "Administrador",
                        Perfil = "Admin",
                        Ativo = true,
                        UltimoAcesso = null
                    }
                );
            });
        }
    }
}