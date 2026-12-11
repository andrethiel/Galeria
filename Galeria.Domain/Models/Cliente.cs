using Galeria.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Galeria.Domain.Models
{
    public class Cliente : Base
    {
        public string Nome { get; private set; }
        public string Email { get; private set; }
        public string Telefone { get; private set; }
        public TipoEnsaio TipoEnsaio { get; set; }
        public Galeria Galeria { get; set; }

        protected Cliente()
        {
        }

        public static Cliente Criar(string nome, string email, string telefone, int tipoEvento)
        {
            var cliente = new Cliente
            {
                Nome = nome,
                Email = email,
                Telefone = telefone,
                TipoEnsaio = (TipoEnsaio)tipoEvento,
            };

            return cliente;
        }

        public void Atualizar(string nome, string email, string telefone)
        {
            AtualizarDados(nome, email, telefone);
            DataAtualizacao = DateTime.Now;
        }

        private void AtualizarDados(string nome, string email, string telefone)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("O nome do cliente é obrigatório.", nameof(nome));

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("O e-mail do cliente é obrigatório.", nameof(email));

            Nome = nome.Trim();
            Email = email.Trim();
            Telefone = telefone?.Trim() ?? string.Empty;
        }

    }
}
