namespace CadastroProjeto.Model
{
    public class ItemCarrinhos
    {
        public int Id { get; set; }
        public int IdProduto{ get; set; }
        public int IdUsuario { get; set; }
        public int Quantidade { get; set; }


        public ItemCarrinhos(int produtoid, int usuarioid, int quantidade)
        {
            IdProduto = produtoid;
            IdUsuario = usuarioid;
            Quantidade = quantidade;
        }

        public ItemCarrinhos()
        {

        }
    }
}
