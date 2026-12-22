using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CadastroProjeto.Dto
{
    public class ProdutoDto
    {
        [Required]
        [DefaultValue("")]
        [RegularExpression(@"^(?=.*\p{L})[\p{L}\s]+$", ErrorMessage = "Um nome de produto deve ter apenas letras")]
        [StringLength(maximumLength:100, MinimumLength = 1)]
        public string Nome { get; set; } = string.Empty;
        [Required]
        [DefaultValue(0)]
        [Range(0.01,10000000)]
        
        public decimal Preco { get; set; }

        [Required]
        [DefaultValue(0)]
        [Range(1, 10000000)]
        public int Quantidade { get; set; }
    }
}
