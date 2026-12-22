using CadastroProjeto.Model;
using Microsoft.EntityFrameworkCore;

namespace CadastroProjeto.Repository
{
    public class ProdutoRepository
    {
        private readonly UsuarioContext _uc;

        public ProdutoRepository(UsuarioContext uc)
        {
            _uc = uc;
        }

        public async Task<List<Produtos>> ListarProduto()
        {
            return await _uc.Produtos.AsNoTracking().ToListAsync();
        }

        public async Task<Produtos?> ListarProdutoID(int id)
        {
            return  await _uc.Produtos.FindAsync(id);

          
        }

        public async Task<bool> ProdutoExiste(string Nome)
        {
            return await _uc.Produtos.AnyAsync(x => x.Nome == Nome);
        }

        public async Task AdicionarProduto(Produtos produto)

        {

           _uc.Produtos.Add(produto);



            await _uc.SaveChangesAsync();


        }

        public async Task AtualizarProduto()
        {
            await _uc.SaveChangesAsync();

        }

        public async Task RemoverProduto(Produtos produtos)
        {
             _uc.Produtos.Remove(produtos);

            await _uc.SaveChangesAsync();

        }
        
    }
    }

