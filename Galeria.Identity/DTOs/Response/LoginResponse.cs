namespace Galeria.Identity.DTOs.Response;

public sealed record LoginResponse(string Token, DateTime ExpiraEm, UsuarioResponse Usuario);
