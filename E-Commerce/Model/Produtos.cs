namespace CadastroProjeto.Model
{
    public class Produtos
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;
        public decimal Preco { get; set;  }
        public int Quantidade { get; set; }

        public Produtos(string nome, decimal preco, int quantidade)
        {
            Nome = nome;
            Preco = preco;
            Quantidade = quantidade;
        }
    }
}
