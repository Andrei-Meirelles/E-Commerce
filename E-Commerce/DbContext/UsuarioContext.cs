using CadastroProjeto.Model;
using Microsoft.EntityFrameworkCore;
using Model;
namespace CadastroProjeto
{
    public class UsuarioContext : DbContext

    {
        public UsuarioContext(DbContextOptions<UsuarioContext> options) : base (options)
        {

        }

        public DbSet<Usuarios> Usuario { get; set; }
        public DbSet<Produtos> Produto { get; set; }

        public DbSet<ItemCarrinhos> ItemCarrinho { get; set; }

    }
}
