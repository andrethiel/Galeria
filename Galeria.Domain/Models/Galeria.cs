using Galeria.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Galeria.Domain.Models
{
    public class Galeria : Base
    {
        public int ClienteId { get; private set; }
        public string? Slug { get; private set; } = string.Empty;
        public StatusGaleria Status { get; private set; }
        public string SenhaHash { get; private set; } = string.Empty;
        public string Token { get; private set; } = string.Empty;
        public bool Notificado { get; private set; } = false;
        public DateTime? DataPublicacao { get; private set; }
        public DateTime? DataExpiracao { get; private set; }
        public List<GaleriaSecao> GaleriaSecao { get; set; }
        public Cliente Cliente { get; set; }

        protected Galeria()
        {
        }

        public static Galeria Criar(
            int clienteId,
            string? slug,
            StatusGaleria status,
            string senhaHash,
            string token)
        {
            return new Galeria()
            {
                ClienteId = clienteId,
                Slug = slug,
                Status = status,
                SenhaHash = senhaHash,
                Token = token,
            };
        }

        public void Atualizar(
            int clienteId,
            string slug,
            StatusGaleria status,
            DateTime? dataPublicacao,
            DateTime? dataExpiracao)
        {
            AtualizarDados(clienteId, slug, status, dataPublicacao, dataExpiracao);
            DataAtualizacao = DateTime.Now;
        }

        public void PublicarGaleria(int id)
        {
            Id = id;
            Status = StatusGaleria.Publicada;
            Notificado = true;
        }

        private void AtualizarDados(
            int clienteId,
            string? slug,
            StatusGaleria status,
            DateTime? dataPublicacao,
            DateTime? dataExpiracao)
        {
            ClienteId = clienteId;
            Slug = slug?.Trim() ?? string.Empty;
            Status = status;            
            DataPublicacao = dataPublicacao;
            DataExpiracao = dataExpiracao;
        }
    }
}
