using System;
using System.Collections.Generic;
using System.Text;

namespace Galeria.Application.DTOs
{
    public class WhatsAppConnectionStatus
    {
        public bool Conectado { get; set; }
        public string QrCode { get; set; } = string.Empty;
        public string Status { get; set; } = "Iniciando";
    }
}
