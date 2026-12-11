using Galeria.Application.Interfaces;
using Galeria.Application.Utils;
using Galeria.Domain.Interfaces;
using MailKit;
using MailKit.Net.Smtp;
using MimeKit;
using MimeKit.Utils;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Galeria.Application.Services
{
    public class ConfiguracaoEmailServices(IConfiguracaoEmailRepository _configuracaoEmailRepository) : IConfiguracaoEmailServices
    {

        public async Task EnviarEmailGaleiraPronta(string destinatario, string link)
        {
            var caminhoArquivo = ObterCaminhoArquivo("template_publicada.html");

            var template = File.ReadAllText(caminhoArquivo);

            template = template.Replace("[link]", link);

            await EnviarEmail(destinatario, "🎉 Sua galeria esta publicada 🎉", template);
        }

        public async Task EnviarEmailLinkDownload(string destinatario)
        {

            var caminhoArquivo = ObterCaminhoArquivo("template_donwload.html");

            var template = File.ReadAllText(caminhoArquivo);

            await EnviarEmail(destinatario, "Solitação de donwload da galeria", template);
        }

        public async Task EnviarEmailLink(string destinatario)
        {

            var caminhoArquivo = ObterCaminhoArquivo("template_publicada.html");

            var template = File.ReadAllText(caminhoArquivo);

            await EnviarEmail(destinatario, "Galeria Pronta!", template);
        }

        private string ObterCaminhoArquivo(string nomeArquivo)
        {
            var diretorio = ArquivoImagem.GetPastaAssembly();
            int posicaoProjWeb = Assembly.GetExecutingAssembly().Location.IndexOf("Galeria.Api");
            if (posicaoProjWeb > 0) diretorio = diretorio.Substring(0, posicaoProjWeb) + @"\Galeria.Application";

            var caminhoArquivo = diretorio + @$"\Email\Template\{nomeArquivo}";

            return caminhoArquivo;
        }

        private async Task EnviarEmail(string destinatario, string assunto, string corpo)
        {
            var config = await _configuracaoEmailRepository.ObterEmail(1);

            MimeMessage message = new MimeMessage();

            message.From.Add(new MailboxAddress("Studio Lizandra Thiel", config.Email));
            message.To.Add(new MailboxAddress("", destinatario));

            message.Subject = assunto;

            BodyBuilder bodyBuilder = new BodyBuilder();

            var image = bodyBuilder.LinkedResources.Add(ObterCaminhoArquivo("logo.jpeg"));
            image.ContentId = MimeUtils.GenerateMessageId();
            image.IsAttachment = false;

            string htmlComLogo = corpo.Replace("[logo]", image.ContentId);

            bodyBuilder.HtmlBody = htmlComLogo;

            message.Body = bodyBuilder.ToMessageBody();

            try
            {
                var clienteSmtp = new SmtpClient();

                clienteSmtp.ServerCertificateValidationCallback = (s, c, h, e) => true;

                await clienteSmtp.ConnectAsync(config.Smtp, config.Porta, MailKit.Security.SecureSocketOptions.Auto);
                await clienteSmtp.AuthenticateAsync(config.Usuario, config.Senha);

                await clienteSmtp.SendAsync(message);
                //clienteSmtp.DisconnectAsync(true);
            }
            catch { throw; }
        }
    }
}
