using Galeria.Application.DTOs;
using Galeria.Application.Interfaces;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Text;
using WhatsAppDotnet;

namespace Galeria.Application.Services
{
    public class WhatsAppServices : IWhatsAppServices, IHostedService
    {
        private readonly WhatsAppClient _client;
        private readonly ILogger<WhatsAppServices> _logger;
        private readonly TaskCompletionSource _ready =
            new(TaskCreationOptions.RunContinuationsAsynchronously);

        public WhatsAppServices(WhatsAppClient client, ILogger<WhatsAppServices> logger)
        {
            _client = client;
            _logger = logger;
        }

        public async Task SendAsync(string numero, string texto, CancellationToken ct = default)
        {
            await _ready.Task.WaitAsync(TimeSpan.FromSeconds(30), ct);
            await _client.SendMessageAsync($"{numero}@c.us", texto);
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            _client.QrReceived += (s, e) =>
        _logger.LogWarning("QR recebido: {Qr}", e.QrCode);

            _client.Authenticated += (s, e) => _logger.LogInformation("Autenticado");
            _client.AuthenticationFailed += (s, e) => _logger.LogError("Falha na autenticação");
            _client.Disconnected += (s, e) => _logger.LogWarning("Desconectado");

            _client.Ready += (s, e) =>
            {
                _logger.LogInformation("WhatsApp pronto");
                _ready.TrySetResult();
            };

            try
            {
                _logger.LogInformation("Iniciando InitializeAsync...");
                await _client.InitializeAsync();
                _logger.LogInformation("InitializeAsync concluído. Iniciando AuthenticateAsync...");
                await _client.AuthenticateAsync();
                _logger.LogInformation("AuthenticateAsync concluído.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao iniciar o WhatsApp");
                throw; // só para debug: a API vai falhar ao subir e mostrar o erro
            }
        }

        public async Task StopAsync(CancellationToken ct) => await _client.DestroyAsync();
    }
}
