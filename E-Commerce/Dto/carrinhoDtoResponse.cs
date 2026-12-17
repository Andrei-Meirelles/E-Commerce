using System.ComponentModel.DataAnnotations;

namespace ECommerce.Dto
{
    public class carrinhoDtoResponse
{

        public int ProdutoId { get; set; }

        [Required]
        [StringLength(maximumLength: 100, MinimumLength = 1)]
        public string Nome { get; set; } = string.Empty;
        [Required]
        [Range(0.01, 10000000)]

        public decimal Preco { get; set; }

        [Required]
        [Range(1, 10000000)]
        public int Quantidade { get; set; }
    }
}
