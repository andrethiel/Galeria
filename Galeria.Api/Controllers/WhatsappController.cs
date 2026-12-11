using Galeria.Api.Controllers.Response;
using Galeria.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Galeria.Api.Controllers
{
    [ApiController]
    public class WhatsappController(IWhatsAppServices _whatsAppServices) : ControllerBase
    {
        [HttpGet]
        [Route("/Whatsapp")]
        public IActionResult Whatsapp()
        {
            var response = _whatsAppServices.SendAsync("5541999143949", "Olá, como você está?");
            return Ok(BaseResponseFactory.Success(response));
        }
    }
}
