using Galeria.Application.Interfaces;
using Galeria.Application.Services;
using Galeria.Domain.Interfaces;
using Galeria.Identity.Context;
using Galeria.Identity.Interfaces;
using Galeria.Identity.Models;
using Galeria.Identity.Options;
using Galeria.Identity.Services;
using Galeria.Infrastructure.Context;
using Galeria.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace Galeria.Api.Dependencia
{
    public static class InjecaoDependencia
    {
        public static void RegisterServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpContextAccessor();
            services.AddDbContext<DataContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
#if DESENVOLVIMENTO
                            options.EnableSensitiveDataLogging().LogTo(Console.WriteLine, LogLevel.Information).EnableDetailedErrors();
#endif
            });

            services.AddDbContext<DataContextIdentity>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
#if DESENVOLVIMENTO
                            options.EnableSensitiveDataLogging().LogTo(Console.WriteLine, LogLevel.Information).EnableDetailedErrors();
#endif
            });

            services.AddIdentityCore<ApplicationUser>(options => options.User.RequireUniqueEmail = true)
                .AddEntityFrameworkStores<DataContextIdentity>();
            services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
            services.AddScoped<IIdentityService, IdentityService>();

            services.AddScoped(typeof(IRepositoryBase<>), typeof(RepositoryBase<>));
            services.AddScoped<IR2StorageService, R2StorageService>(); ;
            services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<DataContext>());
            services.AddScoped<IClienteRepository, ClienteRepository>();
            services.AddScoped<IClienteServices, ClienteServices>();
            services.AddScoped<IGaleriaServices, GaleriaServices>();
            services.AddScoped<IGaleriaRepository, GaleriaRepository>();
            services.AddScoped<IGaleriaSecaoRepository, GaleriaSecaoRepository>();
            services.AddScoped<ISecaoServices, SecaoServices>();
            services.AddScoped<IGaleriaImagemServices, GaleriaImagemServices>();
            services.AddScoped<IGaleriaImagemRepository, GaleriaImagemRepository>();
            services.AddScoped<IConfiguracaoEmailServices, ConfiguracaoEmailServices>();
            services.AddScoped<IConfiguracaoEmailRepository, ConfiguracaoEmailRepository>();
            services.AddScoped<IWhatsAppServices, WhatsAppServices>();
        }
    }
}
