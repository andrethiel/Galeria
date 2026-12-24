using Galeria.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Galeria.Application.Interfaces
{
    public interface IWhatsAppServices
    {
        Task EnviarMensagem(string app, string telefone, string mensagem);
    }
}
