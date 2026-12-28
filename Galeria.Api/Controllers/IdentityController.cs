using Galeria.Api.Controllers.Response;
using Galeria.Identity.DTOs.Request;
using Galeria.Identity.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Galeria.Api.Controllers;

[ApiController]
public sealed class IdentityController(IIdentityService identityService) : ControllerBase
{
    [HttpPost]
    [Route("/CadastrarUsuario")]
    public async Task<IActionResult> CadastrarUsuario([FromBody] UsuarioCreateRequest model)
    {
        var response = await identityService.CadastrarUsuario(model);
        return Ok(BaseResponseFactory.Success(response));
    }

    [HttpPost]
    [Route("/Login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest model)
    {
        var response = await identityService.Login(model, HttpContext);
        return Ok(BaseResponseFactory.Success(response));
    }
}
