using FacadePattern.Interfaces;
using FacadePattern.Models;
using Microsoft.AspNetCore.Mvc;

namespace FacadePattern.Controllers
{
    [ApiController]
    [Route("/api/buy")]
    public class BuyController : ControllerBase
    {
        private readonly IOnlineStoreFacade _facade;

        public BuyController(IOnlineStoreFacade facade)
        {
            _facade = facade;
        }

        [HttpPost]
        public IActionResult Post([FromBody] BuyCreate buyCreate)
        {
            var success = _facade.BuyProduct(buyCreate.ProductId, buyCreate.Amount);
            if (success)
            {
                return Ok("Compra exitosa");
            }
            else
            {
                return BadRequest("Error al realizar la compra.");
            }
        }
    }
}
