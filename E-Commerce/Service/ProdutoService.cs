using CadastroProjeto.Dto;
using CadastroProjeto.Model;
using CadastroProjeto.Repository;
using ECommerce.Return;
using Return;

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


        public async Task<ResultadoOP> AdicionarPServ(ProdutoDto produto)
        {

            if (produto == null)
            {
                return new ResultadoOP
                {
                    status = Status.Dadosinválidos,
                    mensagem = "Dados inválidos"
                };
            }
          
            var Existe = await _rep.ProdutoExiste(produto.Nome);

            if (Existe)
            {
                return new ResultadoOP
                {
                    status = Status.Jaexiste,
                    mensagem = "Produto ja existe"
                };
            }

            var novoproduto = new Produtos(produto.Nome, produto.Preco, produto.Quantidade);
  

            await _rep.AdicionarProduto(novoproduto);

            return new ResultadoOP
            {
                status = Status.Sucesso,
                mensagem = "Produto adicionado",
                Produto = novoproduto
            };



        }
        public async Task<ResultadoOP> AtualizarPServ(int id,ProdutoDto produto)

        {
            if (produto == null)
            {
                return new ResultadoOP
                {
                    status = Status.Dadosinválidos,
                    mensagem = "Dados inválidos"
                };
            }
            var produtoOld = await _rep.ListarProdutoID(id);

            if (produtoOld == null)
            {
                return new ResultadoOP
                {
                    status = Status.NaoEncontrado,
                    mensagem = "Produto não encontrado"
                };
            }

            produtoOld.Nome = produto.Nome;
            produtoOld.Preco = produto.Preco;
            produtoOld.Quantidade = produto.Quantidade;

            await _rep.AtualizarProduto();

            return new ResultadoOP
            {
                status = Status.Sucesso,
                mensagem = "Produto atualizado",
                Produto = produtoOld
            };
        }

        public async Task<ResultadoOP> RemoverPServ(int id)
        {
            var produto = await _rep.ListarProdutoID(id);
            if(produto == null)
            {
                return new ResultadoOP
                {
                    status = Status.NaoEncontrado,
                    mensagem = "Produto não encontrado"
                };
            }
            await _rep.RemoverProduto(produto);

            return new ResultadoOP
            {
                status = Status.Sucesso,
                mensagem = "Produto Removido"
            };


        }
    }
}
