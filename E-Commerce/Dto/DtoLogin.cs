using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CadastroProjeto.Dto
{
    public class DtoLogin
    {
        [Required]
        [DefaultValue("")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DefaultValue("")]
        public string Senha { get; set; } = string.Empty;
        
    }
}
