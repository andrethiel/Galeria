using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Galeria.Identity.Models;

namespace Galeria.Identity.Context
{
    public class DataContextIdentity : IdentityDbContext<ApplicationUser>
    {
        public DataContextIdentity(DbContextOptions<DataContextIdentity> options) : base(options) { }
    }
}
