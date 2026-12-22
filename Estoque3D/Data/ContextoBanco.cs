using Estoque3D.Models;
using Microsoft.EntityFrameworkCore;

namespace Estoque3D.Data
{
    public class ContextoBanco : DbContext
    {
        public ContextoBanco(DbContextOptions<ContextoBanco> opcoes) : base(opcoes) { }

        public DbSet<ConfiguracaoSistema> ConfiguracoesSistema { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Impressora> Impressoras { get; set; }
        public DbSet<Material> Materiais { get; set; }
        public DbSet<Filamento> Filamentos { get; set; }
        public DbSet<Insumo> Insumos { get; set; }
        public DbSet<ProdutoEstoque> ProdutosEstoque { get; set; }
        public DbSet<Impressao> Impressoes { get; set; }
        public DbSet<VendaMarketplace> VendasMarketplace { get; set; }
        public DbSet<MovimentacaoEstoque> MovimentacoesEstoque { get; set; }
    }
}
