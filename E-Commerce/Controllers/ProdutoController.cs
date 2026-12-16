using CadastroProjeto.Dto;
using CadastroProjeto.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;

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
                return NotFound();
            }

            
            return Ok(Plista);

        }


        [Authorize(Roles = "Admin")]
        [HttpPost]

        public async Task<IActionResult> CriarP(ProdutoDto produto)
        {
            var newproduto = await _ps.AdicionarPServ(produto);

            if (newproduto == null)
            {
                return BadRequest();
            }

            return CreatedAtAction(nameof(ListarPId), new { id = newproduto.Id }, newproduto);


        }


        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> AtualizarP(int id, ProdutoDto produtodto)
        {
            if(produtodto == null)
            {
                return BadRequest();
            }

            var produto = await _ps.AtualizarPServ(id, produtodto);

            if (produto == null)
            {
                return NotFound();
            }

            return Ok(produto);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Remover(int id)
        { 
            var produto = await _ps.RemoverPServ(id);

            if (produto == false)
            {
                return NotFound();
            }

            return Ok();
                
        }
            
    }
}
