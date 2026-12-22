using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Dto
{
    public class CarrinhoSemUsuarioid
{
        [DefaultValue(0)]
        [Range(1, int.MaxValue)]
        public int ProdutoId { get; set; }

        [DefaultValue(0)]
        [Range(1, int.MaxValue)]
        public int Quantidade { get; set; }

    }
}
