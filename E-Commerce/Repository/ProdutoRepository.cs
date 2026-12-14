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
            return await _uc.Produto.ToListAsync();
        }

        public async Task<Produtos?> ListarProdutoID(int id)
        {
            return  await _uc.Produto.FindAsync(id);

          
        }

        public async Task AdicionarProduto(Produtos produto)

        {

           _uc.Produto.Add(produto);



            await _uc.SaveChangesAsync();


        }

        public async Task AtualizarProduto(Produtos produtos)
        {
            await _uc.SaveChangesAsync();

        }

        public async Task RemoverProduto(Produtos produtos)
        {
             _uc.Produto.Remove(produtos);

            await _uc.SaveChangesAsync();

        }
        
    }
    }

