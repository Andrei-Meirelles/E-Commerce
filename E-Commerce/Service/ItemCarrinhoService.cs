using CadastroProjeto.Model;
using CadastroProjeto.Repository;
using ECommerce.Dto;

namespace CadastroProjeto.Service
{
    public class ItemCarrinhoService
    {

        private readonly ItemCarrinhoRepository _rep;
        private readonly ProdutoRepository _repP;

        public ItemCarrinhoService(ItemCarrinhoRepository rep, ProdutoRepository repP)
        {
            _rep = rep;
            _repP = repP;
        }


        public async Task<List<carrinhoDtoResponse>> Get(int id)
        {
            var carrinho = await _rep.ListarCarrinho(id);
            List<carrinhoDtoResponse> carrinhodto = new List<carrinhoDtoResponse>();


           

            foreach (var idP in carrinho)
            {



                var item = (await _repP.ListarProdutoID(idP.Id));

                if (item == null)
                {
                    continue;
                }

                var carrinhodtos = new carrinhoDtoResponse()
                {
                    Nome = item.Nome,
                    Preco = item.Preco,
                    ProdutoId = item.Id,
                    Quantidade = idP.Quantidade

                };


               
                carrinhodto.Add(carrinhodtos);

             


            }


            return carrinhodto;
      

          

        }



        public async Task<bool?> AdicionarProduto(CarrinhoDto carrinho,int id)
        {

            var produto = await _repP.ListarProdutoID(carrinho.ProdutoId);
            if (produto == null)
            {
                return null;
            }

            var carrinhonovo = new ItemCarrinhos(produto.Id, id, carrinho.Quantidade);

            if(carrinho.Quantidade > produto.Quantidade)
            {
                return false;
            }

            await _rep.AdicionarNoCarrinho(carrinhonovo);

            return true;


        }

        public async Task<ItemCarrinhos?> Atualizarcarrinho(int id,int usuarioid,CarrinhoDtoQuantidade quantidade)
        {

            if (quantidade == null)
            {
                return null;
            }
            var produtoVelho = await _rep.ListarCarrinhoId(id, usuarioid);


            if (produtoVelho == null)
            {
                return null;
            }
            var produto = await _repP.ListarProdutoID(produtoVelho.ProdutoId);

            if (produto == null)
            {
                return null;
            }


            if (quantidade.Quantidade > produto.Quantidade)
            {
                return null;

            }
            produtoVelho.Quantidade = quantidade.Quantidade;



            await _rep.Atualizarcarrinho();

            return produtoVelho;




        }

        public async Task<bool> RemoverCarrinho(int id, int usuarioid)
        {





        }



    }
}
