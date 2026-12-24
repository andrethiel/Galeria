using Galeria.Api.Controllers.Response;
using Galeria.Application.DTOs.Request;
using Galeria.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Galeria.Api.Controllers
{
    [ApiController]
    [Route("Whatsapp")]
    public class WhatsappController(IWhatsAppServices _whatsAppServices) : ControllerBase
    {

        [HttpPost("send")]
        public async Task<IActionResult> SendMessage(
            [FromBody] WhatsAppSendRequest request,
            CancellationToken cancellationToken)
        {
            return Ok();
        }
    }
}
