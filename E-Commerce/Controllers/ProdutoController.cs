using CadastroProjeto.Dto;
using CadastroProjeto.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using ECommerce.Return;

namespace CadastroProjeto.Controllers
{

    [ApiController]
    [Route("api/[Controller]")]
    public class ProdutoController : ControllerBase
    {
        private readonly ProdutoService _ps;

        public ProdutoController(ProdutoService ps)
        {
            _ps = ps;
        }


        [Authorize(Roles = "Usuario")]
        [HttpGet]

        public async Task<IActionResult> ListarP()
        {
            var Plista = await _ps.ListarPServ(); 
           
            return Ok(Plista);

        }


        [Authorize(Roles = "Usuario")]
        [HttpGet("{id}")]



        public async Task<IActionResult> ListarPId(int id)
        {
            var Plista = await _ps.ListarPServID(id);

            if (Plista == null)
            {
                return NotFound("Produto não encontrado");
            }

            
            return Ok(Plista);

        }


        [Authorize(Roles = "Admin")]
        [HttpPost]

        public async Task<IActionResult> CriarP([FromForm]ProdutoDto produto)
        {
            var newproduto = await _ps.AdicionarPServ(produto);


            switch (newproduto.status)
            {
                case Status.Sucesso:
                    return CreatedAtAction(nameof(ListarPId), new { id = newproduto.Produto!.Id }, newproduto.Produto);


                case Status.Dadosinválidos:
                    return BadRequest(newproduto.mensagem);

                case Status.Jaexiste:
                    return Conflict(newproduto.mensagem);


                default:
                    return StatusCode(500);


            }

        }


        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> AtualizarP(int id, [FromForm]ProdutoDto produtodto)
        {
          

            var produto = await _ps.AtualizarPServ(id, produtodto);

            switch (produto.status)
            {
                case Status.Sucesso:
                    return Ok(produto.Produto);


                case Status.Dadosinválidos:
                    return BadRequest(produto.mensagem);

                case Status.NaoEncontrado:
                    return NotFound(produto.mensagem);


                default:
                    return StatusCode(500);


            }

           
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Remover(int id)
        { 
            var produto = await _ps.RemoverPServ(id);

            switch (produto.status)
            {
                case Status.Sucesso:
                    return NoContent();


                case Status.Dadosinválidos:
                    return BadRequest(produto.mensagem);

                case Status.NaoEncontrado:
                    return NotFound(produto.mensagem);


                default:
                    return StatusCode(500);


            }

          
                
        }
            
    }
}
