using System.ComponentModel.DataAnnotations;

namespace ECommerce.Dto
{
    public class CarrinhoDtoQuantidade


{

        
        [Range(1,1000000)]
        public int Quantidade { get; set; }



}
}
