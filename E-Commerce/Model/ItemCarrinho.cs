namespace CadastroProjeto.Model
{
    public class ItemCarrinhos
    {
        public int Id { get; set; }
        public int ProdutoId { get; set; }
        public int UsuarioId { get; set; }
        public int Quantidade { get; set; }


        public ItemCarrinhos(int produtoid, int usuarioid, int quantidade)
        {
            ProdutoId = produtoid;
            UsuarioId = usuarioid;
            Quantidade = quantidade;
        }


    }
}
