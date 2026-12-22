using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace CadastroProjeto.Dto
{
    public class UsuarioDto
    {

        [Required]
        [DefaultValue("")]
        [RegularExpression(@"^(?=.*\p{L})[\p{L}\s]+$", ErrorMessage = "Nome so pode conter letras, sem números e simbólos")]
        [StringLength(maximumLength:100, MinimumLength = 1, ErrorMessage = "Entre 1 a 100 caracteres")]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [EmailAddress(ErrorMessage = "Email inválido")]
        [DefaultValue("")]
        [StringLength(maximumLength: 100, ErrorMessage = "ate 100 caracteres")]
        public string Email { get; set; } = string.Empty;

        [DefaultValue("")]
        [Required]
        [RegularExpression(@"^(?=.*[a-zA-Z])(?=.*\d)(?!.*(?:123|234|345|456|567|678|789|987|876|765|654|543|432|321)).+$",
    ErrorMessage = "Senha fraca.")]
        [StringLength(maximumLength:60, MinimumLength = 8, ErrorMessage = "De 8 a 60 caracteres")]
        public string Senha { get; set; } = string.Empty;
        

        
    }
}
