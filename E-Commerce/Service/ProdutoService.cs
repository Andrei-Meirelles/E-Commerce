using CadastroProjeto.Dto;
using CadastroProjeto.Model;
using CadastroProjeto.Repository;

namespace CadastroProjeto.Service
{
    public class ProdutoService
    {

        private readonly ProdutoRepository _rep;


            public ProdutoService(ProdutoRepository rep)
        {
            _rep = rep;
        }


        public async Task<List<Produtos>> ListarPServ()
        {
            return await _rep.ListarProduto();
        }
        public async Task<Produtos?> ListarPServID(int id)
        {
            var produtoid = await _rep.ListarProdutoID(id);

            if( produtoid == null)
            {
                return null;
            }
            return produtoid;
        }


        public async Task<Produtos?> AdicionarPServ(ProdutoDto produto)
        {
            if (produto == null)
            {
                return null;
            }

            var novoproduto = new Produtos(produto.Nome, produto.Preco, produto.Quantidade);

            await _rep.AdicionarProduto(novoproduto);

            return novoproduto;



        }
        public async Task<Produtos?> AtualizarPServ(int id,ProdutoDto produto)

        {
            if (produto == null)
            {
                return null;
            }
            var produtoOld = await _rep.ListarProdutoID(id);

            if (produtoOld == null)
            {
                return null;
            }

            produtoOld.Nome = produto.Nome;
            produtoOld.Preco = produto.Preco;
            produtoOld.Quantidade = produto.Quantidade;

            await _rep.AtualizarProduto();

            return produtoOld;

        }

        public async Task<bool> RemoverPServ(int id)
        {
            var produto = await _rep.ListarProdutoID(id);
            if(produto == null)
            {
                return false;
            }
            await _rep.RemoverProduto(produto);

            return true;


        }
    }
}
