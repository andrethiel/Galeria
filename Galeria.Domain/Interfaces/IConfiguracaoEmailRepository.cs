using Galeria.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Galeria.Domain.Interfaces
{
    public interface IConfiguracaoEmailRepository
    {
        Task<EmailConfiguracao> ObterEmail(int id);
    }
}
