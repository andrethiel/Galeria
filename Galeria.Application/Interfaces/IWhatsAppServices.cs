using Galeria.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Galeria.Application.Interfaces
{
    public interface IWhatsAppServices
    {
        Task SendAsync(string numero, string texto, CancellationToken ct = default);
    }
}
