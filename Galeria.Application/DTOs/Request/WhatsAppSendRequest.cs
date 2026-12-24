using System.ComponentModel.DataAnnotations;

namespace Galeria.Application.DTOs.Request
{
    public class WhatsAppSendRequest
    {
        [Required]
        [StringLength(30)]
        public string Telefone { get; set; } = string.Empty;

        [Required]
        [StringLength(4096)]
        public string Mensagem { get; set; } = string.Empty;
    }
}
