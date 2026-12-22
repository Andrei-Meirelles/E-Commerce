using CadastroProjeto.Dto;
using CadastroProjeto.Service;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace CadastroProjeto.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {

        private readonly UsuarioService _Serv;

        public UsuarioController(UsuarioService serv)
        {
            _Serv = serv;
        }

        [HttpPost("Cadastrar")]
        public async Task<IActionResult> Cadastrar([FromForm]UsuarioDto usuariodto)
        {
            var cadastrar = await _Serv.Cadastrar(usuariodto);

            if (!cadastrar.Item1)
            {
                return BadRequest(cadastrar.mensagem);
            }

            return Created("", new { message = "Cadastro finalizado" });



        }
        [HttpPost("login")]

        public async Task<IActionResult> Login ([FromForm]DtoLogin logindto)
        {
            var login = await _Serv.Login(logindto);

            if (!login.Item1)
            {
                return NotFound(login.mensagem);
            }

            return Ok($"Login efetuado\n\nToken:{login}");


        } 




    }
}

