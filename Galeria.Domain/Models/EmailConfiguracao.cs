using System;
using System.Collections.Generic;
using System.Text;

namespace Galeria.Domain.Models
{
    public class EmailConfiguracao: Base
    {
        public string Smtp { get; set; }
        public string Usuario { get; set; }
        public string Senha { get; set; }
        public int Porta { get; set; }
        public string Email { get; set; }

    }
}
