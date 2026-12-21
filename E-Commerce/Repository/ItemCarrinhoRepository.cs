using CadastroProjeto.Model;
using Microsoft.EntityFrameworkCore;
using Model;

namespace CadastroProjeto.Repository
{
    public class ItemCarrinhoRepository
    {

        private readonly UsuarioContext _repo;

        public ItemCarrinhoRepository(UsuarioContext repo)
        {
            _repo = repo;
        }


        public async Task<List<ItemCarrinhos>> ListarCarrinho(int id)
        {
            return await _repo.ItemCarrinho.Where(x => x.IdUsuario == id).ToListAsync();
        }

        public async Task<ItemCarrinhos?> ListarCarrinhoId(int id,int usuariosid)
        {
            return await _repo.ItemCarrinho.FirstOrDefaultAsync(x => x.Id == id && x.IdUsuario == usuariosid);
        }

        public async Task<ItemCarrinhos?> FirstOrDefault(int ProdutoId, int UsuarioId)
        {
            return await _repo.ItemCarrinho.FirstOrDefaultAsync(x => x.IdProduto == ProdutoId && x.IdUsuario == UsuarioId);
        }




        public async Task AdicionarNoCarrinho(ItemCarrinhos carrinho)

        {

            _repo.ItemCarrinho.Add(carrinho);



            await _repo.SaveChangesAsync();


        }

        public async Task Atualizarcarrinho()
        {
            await _repo.SaveChangesAsync();

        }

        public async Task RemoverPCarrinho(ItemCarrinhos itemCarrinho)
        {
            _repo.ItemCarrinho.Remove(itemCarrinho);

            await _repo.SaveChangesAsync();

        }


        
    }
}
