using System.ComponentModel.DataAnnotations;

namespace ECommerce.Dto
{
    public class carrinhoDtoResponse
{

        public int ProdutoId { get; set; }

        public string Nome { get; set; } = string.Empty;
        

        public decimal Preco { get; set; }

         public int Quantidade { get; set; }
    }
}
