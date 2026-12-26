using Amazon.S3;
using FluentValidation.AspNetCore;
using Galeria.Api.Dependencia;
using Galeria.Api.Extensions;
using Galeria.Application.DTOs;
using Galeria.Application.Interfaces;
using Galeria.Application.Services;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;
using System.Threading.RateLimiting;


var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

builder.Services.Configure<CloudflareR2Settings>(
    builder.Configuration.GetSection("CloudflareR2"));

builder.Services.AddSingleton<IAmazonS3>(sp =>
{
    var settings = sp.GetRequiredService<
        IOptions<CloudflareR2Settings>>().Value;

    var config = new AmazonS3Config
    {
        ServiceURL =
            $"https://{settings.AccountId}.r2.cloudflarestorage.com",

        AuthenticationRegion = "auto",
        ForcePathStyle = true
    };

    return new AmazonS3Client(
        settings.AccessKeyId,
        settings.SecretAccessKey,
        config
    );
});


builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMemoryCache();
builder.Services.AddAuthorization();

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("api", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 100,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0,
            AutoReplenishment = true
        }));
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy
             .SetIsOriginAllowed(origin =>
             {
                 if (Uri.TryCreate(origin, UriKind.Absolute, out var uri))
                 {
                     return uri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase) ||
                            uri.Host.EndsWith("studiolizandrathiel.com.br", StringComparison.OrdinalIgnoreCase);
                 }
                 return false;
             })
             .AllowCredentials()
             .WithHeaders("Content-Type", "X-Requested-With", "X-CSRF-TOKEN")
             .WithExposedHeaders("X-CSRF-TOKEN")
             .WithMethods("GET", "POST", "PUT", "DELETE"));
});

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
});

builder.Services.RegisterServices(builder.Configuration);


var app = builder.Build();

if (app.Environment.IsDevelopment() || app.Environment.IsStaging())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler(new ExceptionHandlerOptions
    {
        StatusCodeSelector = exception => exception switch
        {
            ApplicationException => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError
        }
    });
    app.UseHsts();
}

if (!Directory.Exists(Path.Combine(Directory.GetCurrentDirectory().Replace("wwwroot", ""), "Imagens")))
{
    Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory().Replace("wwwroot", ""), "Imagens"));
}

app.UseStaticFiles(

    new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory().Replace("wwwroot", ""), "Imagens")),
        RequestPath = "/Imagens"
    });

app.UseCustomExceptionMiddleware();
app.UseAntiforgery();
app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("AllowFrontend");
app.UseRateLimiter();
app.UseAuthorization();
app.MapControllers().RequireRateLimiting("api");

app.UseRequestLocalization("pt-BR");

app.Run();
