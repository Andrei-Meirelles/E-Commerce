using BCrypt.Net;
using CadastroProjeto.Dto;
using CadastroProjeto.Repository;
using Microsoft.IdentityModel.Tokens;
using Model;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CadastroProjeto.Service
{
    public class UsuarioService
    {

        private readonly UsuarioRepository _Repo;
        private readonly IConfiguration _configuration;

        public UsuarioService(UsuarioRepository repo, IConfiguration configuration)
        {
            _Repo = repo;
            _configuration = configuration;
        }

        public async Task<bool> Cadastrar(UsuarioDto usuarioDto)
        {
            if (usuarioDto == null)
            {
                return false;
            }

            

            string senhasegura = BCrypt.Net.BCrypt.HashPassword(usuarioDto.Senha);
            var usuarionovo = new Usuarios(usuarioDto.Nome, usuarioDto.Email, senhasegura);
            await _Repo.Cadastrar(usuarionovo);

            return true;

        }

        public async Task<string?> Login(DtoLogin dtoLogin)
        {
            if (dtoLogin == null)
            {
                return null;
            }
            var emailexist = await _Repo.FirstOrDefault(dtoLogin.Email);
            if(emailexist == null)
            {
                return null;

            }

            bool senhaver = BCrypt.Net.BCrypt.Verify(dtoLogin.Senha, emailexist.Senha);

            if(!senhaver)
            {
                return null;
            }

            var tokenhandler = new JwtSecurityTokenHandler();

            var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!);

            var tokendescriptor = new SecurityTokenDescriptor()

            {
                Subject = new ClaimsIdentity(new[]
            {

                new Claim(ClaimTypes.Name, dtoLogin.Email),
                new Claim(ClaimTypes.Role, emailexist.Cargo),
                new Claim(ClaimTypes.NameIdentifier, emailexist.Id.ToString())

            }),




            Expires = DateTime.UtcNow.AddHours(2),

            Issuer = _configuration["Jwt:Issuer"],
            Audience = _configuration["Jwt:Audience"],

            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)

            };

            var RealToken = tokenhandler.CreateToken(tokendescriptor);
            var token = tokenhandler.WriteToken(RealToken);


            return token;


        }


    }
}
