using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Galeria.Identity.DTOs.Request;
using Galeria.Identity.DTOs.Response;
using Galeria.Identity.Interfaces;
using Galeria.Identity.Models;
using Galeria.Identity.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Galeria.Identity.Services;

public sealed class IdentityService(
    UserManager<ApplicationUser> userManager,
    IOptions<JwtOptions> jwtOptions) : IIdentityService
{
    private const string TokenCookieName = "galeria_access_token";

    public async Task<UsuarioResponse> CadastrarUsuario(UsuarioCreateRequest model)
    {
        ArgumentNullException.ThrowIfNull(model);
        var email = model.Email.Trim();
        var user = new ApplicationUser { Nome = model.Nome.Trim(), Email = email, UserName = email };
        var result = await userManager.CreateAsync(user, model.Senha);
        if (!result.Succeeded)
            throw new ApplicationException(string.Join(" ", result.Errors.Select(error => error.Description)));
        return ToResponse(user);
    }

    public async Task<LoginResponse> Login(LoginRequest model, HttpContext httpContext)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(httpContext);
        var user = await userManager.FindByEmailAsync(model.Email.Trim());
        if (user is null || !await userManager.CheckPasswordAsync(user, model.Senha))
            throw new ApplicationException("E-mail ou senha inválidos.");

        var options = jwtOptions.Value;
        if (string.IsNullOrWhiteSpace(options.Key) || Encoding.UTF8.GetByteCount(options.Key) < 32)
            throw new InvalidOperationException("A chave JWT deve ter pelo menos 32 bytes.");
        var expiresAt = DateTime.UtcNow.AddMinutes(options.ExpirationMinutes);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email!),
        };
        var credentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Key)), SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(issuer: options.Issuer, audience: options.Audience, claims: claims, expires: expiresAt, signingCredentials: credentials);
        var tokenValue = new JwtSecurityTokenHandler().WriteToken(token);
        httpContext.Response.Cookies.Append(TokenCookieName, tokenValue, new CookieOptions
        {
            HttpOnly = true, Secure = httpContext.Request.IsHttps, SameSite = SameSiteMode.Lax, Expires = expiresAt
        });
        return new LoginResponse(tokenValue, expiresAt, ToResponse(user));
    }

    private static UsuarioResponse ToResponse(ApplicationUser user) => new(user.Id);
}
