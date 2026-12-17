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


        public async Task<IActionResult> Get(CarrinhoDto carrinho)
        {

            var usuarioid = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

           var carrinhoLista = await _ics.Get(usuarioid);

           

            return Ok(carrinhoLista);
        }

        [HttpPost]

        public async Task<IActionResult> AdicionarCarrinho(CarrinhoDto carrinhoDto)
        {
            var claim = (User.FindFirst(ClaimTypes.NameIdentifier));

            if (claim == null || int.TryParse(claim.Value, out int usuarioid))

            {
                return Unauthorized();

            }


           var cadastro = await _ics.AdicionarProduto(carrinhoDto, usuarioid);



            return Created($"Post/AdicionarCarrinho", cadastro);


           
        }
    }
}
