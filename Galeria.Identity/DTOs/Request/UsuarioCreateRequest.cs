namespace Galeria.Identity.DTOs.Request;

public sealed record UsuarioCreateRequest(string Nome, string Email, string Senha);
