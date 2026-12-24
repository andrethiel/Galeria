using Galeria.Application.Interfaces;
using System.Text;
using System.Text.Json;

namespace Galeria.Application.Services
{
    public class WhatsAppServices : IWhatsAppServices
    {
        string Url = "http://whatsapp-server.runasp.net";
        public async Task EnviarMensagem(string app, string telefone, string mensagem)
        {
            if (string.IsNullOrWhiteSpace(app))
                throw new ApplicationException("O app é obrigatório.");

            var telefoneNormalizado = new string(
                (telefone ?? string.Empty).Where(char.IsDigit).ToArray());

            // Formato: 55 + DDD (2 dígitos) + número local (9 dígitos).
            // Remove o 9 excedente após o DDD, mantendo o DDI e o DDD.
            if (telefoneNormalizado.Length == 13 &&
                telefoneNormalizado.StartsWith("55", StringComparison.Ordinal) &&
                telefoneNormalizado[4] == '9')
            {
                telefoneNormalizado = telefoneNormalizado.Remove(4, 1);
            }

            using var client = new HttpClient();

            using StringContent jsonContent = new(JsonSerializer.Serialize(new
            {
                phone = telefoneNormalizado,
                message = mensagem
            }), Encoding.UTF8, "application/json");



            using var response = await client.PostAsync($"{Url}/whatsapp/{app}/send", jsonContent);
            var responseString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new ApplicationException(
                    $"Erro ao enviar mensagem (HTTP {(int)response.StatusCode}).");
        }
    }
}
