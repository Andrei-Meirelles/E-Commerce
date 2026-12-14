using CadastroProjeto.Model;
using Microsoft.EntityFrameworkCore;

namespace CadastroProjeto.Repository
{
    public class ItemCarrinho
    {

        private readonly UsuarioContext _repo;

        public ItemCarrinho(UsuarioContext repo)
        {
            _repo = repo;
        }


        public async Task<List<ItemCarrinhos>> ListarCarrinho()
        {
            return await _repo.ItemCarrinho.ToListAsync();
        }


        public async Task AdicionarNoCarrinho(ItemCarrinhos carrinho)

        {

            _repo.ItemCarrinho.Add(carrinho);



            await _repo.SaveChangesAsync();


        }

        public async Task Atualizarcarrinho(ItemCarrinhos itemCarrinhos)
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
