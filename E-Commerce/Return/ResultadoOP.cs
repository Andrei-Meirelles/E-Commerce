using CadastroProjeto.Model;
using ECommerce.Return;

namespace Return
{
    public class ResultadoOP
{

        public Status status { get; set; }
        public string mensagem { get; set; } = string.Empty;
        public Produtos? Produto { get; set; }
}
}
