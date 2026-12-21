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



                var item = (await _repP.ListarProdutoID(idP.IdProduto));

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



        public async Task<bool?> AdicionarProduto(CarrinhoSemUsuarioid carrinho,int usuarioid)
        {

            var produto = await _repP.ListarProdutoID(carrinho.ProdutoId);
            if (produto == null)
            {
                return null;
            }
            var existe = await _rep.FirstOrDefault(produto.Id, usuarioid);
            if (existe == null)
            {
                var carrinhonovo = new ItemCarrinhos(produto.Id, usuarioid, carrinho.Quantidade);

                if (carrinho.Quantidade > produto.Quantidade || carrinho.Quantidade <= 0)
                {
                    return false;
                }


             


                await _rep.AdicionarNoCarrinho(carrinhonovo);



                return true;



            }


            else
            {

                var TotalQ = carrinho.Quantidade + existe.Quantidade;

                if (TotalQ > produto.Quantidade || TotalQ <= 0 || carrinho.Quantidade <= 0)
                {
                    return false;
                }

 

             


               
                existe.Quantidade = TotalQ;

              


                await _rep.Atualizarcarrinho();



                return true;

            }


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
            var produto = await _repP.ListarProdutoID(produtoVelho.IdProduto);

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

            var usuario = await _rep.ListarCarrinhoId(id, usuarioid);

            if (usuario == null)
            {
                return false;
            }

            await _rep.RemoverPCarrinho(usuario);


            return true;


                



        }



    }
}
