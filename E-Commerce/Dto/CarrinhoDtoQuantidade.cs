using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Dto
{
    public class CarrinhoDtoQuantidade


{

        [DefaultValue(0)]
        [Range(1, int.MaxValue)]
        public int Quantidade { get; set; }



}
}
