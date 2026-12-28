using Microsoft.AspNetCore.Identity;

namespace Galeria.Identity.Models;

public sealed class ApplicationUser : IdentityUser
{
    public string Nome { get; set; } = string.Empty;
}
