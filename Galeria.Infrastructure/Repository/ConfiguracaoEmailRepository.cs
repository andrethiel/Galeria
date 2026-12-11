using Galeria.Domain.Interfaces;
using Galeria.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Galeria.Infrastructure.Repository
{
    public class ConfiguracaoEmailRepository(IRepositoryBase<EmailConfiguracao> _repositoryBase) : IConfiguracaoEmailRepository
    {
        public async Task<EmailConfiguracao> ObterEmail(int id) => await _repositoryBase.ObterPorId(id);
    }
}
