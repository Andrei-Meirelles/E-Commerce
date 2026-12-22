using CadastroProjeto.Service;
using ECommerce.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CadastroProjeto.Controllers
{

    [ApiController]
    [Route("api/[Controller]")]
    public class ItemCarrinhoController : ControllerBase
    {

        private readonly ItemCarrinhoService _ics;


        public ItemCarrinhoController(ItemCarrinhoService ics)

        {
            _ics = ics;
        }

        [HttpGet]


        public async Task<IActionResult> Get()
        {

            var claim = (User.FindFirst(ClaimTypes.NameIdentifier));

            if (claim == null || !int.TryParse(claim.Value, out int usuarioid))

            {
                return Unauthorized();

            }

            var carrinhoLista = await _ics.Get(usuarioid);

           

            return Ok(carrinhoLista);
        }

        [HttpPost]

        public async Task<IActionResult> AdicionarCarrinho([FromForm]CarrinhoSemUsuarioid carrinhodto)
        {
            var claim = (User.FindFirst(ClaimTypes.NameIdentifier));

            if (claim == null || !int.TryParse(claim.Value, out int usuarioid))

            {
                return Unauthorized();

            }


           var cadastro = await _ics.AdicionarProduto(carrinhodto, usuarioid);



            return Created($"Post/AdicionarCarrinho", cadastro);


           
        }
        [HttpPut("{id}")]


        public async Task<IActionResult> AtualizarCarrinho([FromForm]int id,CarrinhoDtoQuantidade quantidade)

        {
            var claim = (User.FindFirst(ClaimTypes.NameIdentifier));

            if (claim == null || !int.TryParse(claim.Value, out int usuarioid))

            {
                return Unauthorized();

            }

            var atualizarCarrinho = await _ics.Atualizarcarrinho(id, usuarioid, quantidade);


            if (atualizarCarrinho == null)
            {
                return NotFound();
            }

            return Ok();

        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> DeletarCarrinhoId([FromForm]int id)
        {

            var claim = (User.FindFirst(ClaimTypes.NameIdentifier));

            if (claim == null || !int.TryParse(claim.Value, out int usuarioid))
            {
                return Unauthorized();
            }


            var deletarCarrinho = await _ics.RemoverCarrinho(id,usuarioid);

            if (deletarCarrinho == false)
            {

                return NotFound();
                    
            }


            return Ok();

        }


        
                
        
        
    }
}
