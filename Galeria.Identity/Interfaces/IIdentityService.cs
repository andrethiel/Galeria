using Galeria.Identity.DTOs.Request;
using Galeria.Identity.DTOs.Response;
using Microsoft.AspNetCore.Http;

namespace Galeria.Identity.Interfaces;

public interface IIdentityService
{
    Task<UsuarioResponse> CadastrarUsuario(UsuarioCreateRequest model);
    Task<LoginResponse> Login(LoginRequest model, HttpContext httpContext);
}
