using CadastroProjeto.Dto;
using CadastroProjeto.Service;
using Microsoft.AspNetCore.Mvc;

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

        [HttpGet]

        public async Task<IActionResult> ListarP()
        {
            var Plista = await _ps.ListarPServ(); 

           if (Plista.Count == 0)
            {
                return NotFound();
            }
            return Ok(Plista);

        }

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

        [HttpPost]

        public async Task<IActionResult> CriarP(ProdutoDto produto)
        {
            await _ps.AdicionarPServ(produto);

            return Created("", produto);


        }


        public async Task<IActionResult> Remover(int id)
        { 
                await _ps.RemoverPServ(id);
            return Ok();
                
        }
            
    }
}
