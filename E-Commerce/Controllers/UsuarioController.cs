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
        public async Task<IActionResult> Cadastrar(UsuarioDto usuariodto)
        {
            var cadastrar = await _Serv.Cadastrar(usuariodto);

            if (!cadastrar)
            {
                return BadRequest(new { message = "Dados inválidos" });
            }

            return Created("", new { message = "Cadastro finalizado" });



        }
        [HttpPost("login")]

        public async Task<IActionResult> Login (DtoLogin logindto)
        {
            var login = await _Serv.Login(logindto);

            if (login == null)
            {
                return NotFound("Usuario não encontrado");
            }

            return Ok($"Login efetuado\n\nToken:{login}");


        } 




    }
}

