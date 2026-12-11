using System;
using System.Collections.Generic;
using System.Text;

namespace Galeria.Application.Interfaces
{
    public interface IConfiguracaoEmailServices
    {
        Task EnviarEmailLink(string destinatario);
        Task EnviarEmailLinkDownload(string destinatario);
        Task EnviarEmailGaleiraPronta(string destinatario, string link);
    }
}
