using Microsoft.AspNetCore.Http;
using SkiaSharp;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Text;

namespace Galeria.Application.Utils
{
    public class ArquivoImagem
    {
        public static void Imagem(IFormFile arquivo, string nomeArquivo)
        {
            try
            {
                var extensao = Path.GetExtension(arquivo.FileName).ToLower();
                var extensoesPermitidas = new[] { ".jpg", ".jpeg", ".png", ".webp" };

                if (!extensoesPermitidas.Contains(extensao))
                    throw new Exception("Formato de imagem não suportado.");

                string nomeArquivoNovo = NomeArquivoLocal(nomeArquivo);
                string pastaDestino = Path.Combine(Directory.GetCurrentDirectory().Replace("wwwroot", ""), $"Imagens");

                string caminhoCompleto = Path.Combine(pastaDestino, nomeArquivoNovo);

                // O nome recebido pode conter subpastas (por exemplo: "17/arquivo.webp").
                // Criar somente "Imagens" não é suficiente para o File.Create.
                string? diretorioArquivo = Path.GetDirectoryName(caminhoCompleto);
                if (string.IsNullOrWhiteSpace(diretorioArquivo))
                    throw new InvalidOperationException("Não foi possível determinar o diretório da imagem.");

                Directory.CreateDirectory(diretorioArquivo);

                using var stream = arquivo.OpenReadStream();
                using var codec = SKCodec.Create(stream);
                using var bitmap = codec is null ? null : SKBitmap.Decode(codec);

                if (bitmap == null)
                    throw new Exception("Arquivo de imagem inválido.");

                using var bitmapOrientado = CorrigeOrientacao(bitmap, codec!.EncodedOrigin);
                SKBitmap bitmapFinal = bitmapOrientado ?? bitmap;

                using var image = SKImage.FromBitmap(bitmapFinal);
                using var data = image.Encode(SKEncodedImageFormat.Webp, 75);
                using var output = File.Create(caminhoCompleto);

                data.SaveTo(output);
            }
            catch
            {
                throw;
            }
        }

        public static string FormataURL(string imagem, IHttpContextAccessor httpContextAccessor, IHostEnvironment environment)
        {
            if (string.IsNullOrEmpty(imagem))
            {
                return string.Empty;
            }

            var request = httpContextAccessor.HttpContext?.Request;
            var baseUrl = environment.IsDevelopment() && request is not null
                ? $"{request.Scheme}://{request.Host}"
                : "https://studiolizandra.runasp.net";

            //return string.Format("{0}://{1}/Imagens/{2}", request.Scheme, request.Host, imagem.Replace(".jpg", ".webp"));
            return $"{baseUrl}/Imagens/{imagem.Replace(".jpg", ".webp")}";
        }

        public static string RemoveURL(string imagem)
        {
            var arquivo = imagem.Split("/");

            return arquivo.Last().Trim();
        }

        public static void DeletaArquivo(string nomeArquivo)
        {
            if (string.IsNullOrWhiteSpace(nomeArquivo))
                return;

            var pastaDestino = Path.Combine(Directory.GetCurrentDirectory().Replace("wwwroot", ""), "Imagens");
            var caminho = Path.Combine(pastaDestino, NomeArquivoLocal(nomeArquivo));

            if (File.Exists(caminho))
            {
                File.Delete(caminho);
            }
        }

        public static void DeletaImagem(string nomeArquivo)
        {
            if (string.IsNullOrWhiteSpace(nomeArquivo))
                return;

            var pastaDestino = Path.Combine(Directory.GetCurrentDirectory().Replace("wwwroot", ""), "Imagens");
            var caminho = Path.Combine(pastaDestino, nomeArquivo);

            if (File.Exists(caminho))
                File.Delete(caminho);
        }

        private static string NomeArquivoLocal(string nomeArquivo)
        {
            return $"{nomeArquivo.Replace(".jpg", "")}.webp";
        }

        private static SKBitmap? CorrigeOrientacao(SKBitmap bitmap, SKEncodedOrigin origem)
        {
            var gira90 = origem is SKEncodedOrigin.RightTop or SKEncodedOrigin.LeftBottom;
            if (origem is SKEncodedOrigin.TopLeft or SKEncodedOrigin.Default)
                return null;

            var largura = gira90 ? bitmap.Height : bitmap.Width;
            var altura = gira90 ? bitmap.Width : bitmap.Height;
            var resultado = new SKBitmap(largura, altura);
            using var canvas = new SKCanvas(resultado);

            switch (origem)
            {
                case SKEncodedOrigin.RightTop:
                    canvas.Translate(largura, 0);
                    canvas.RotateDegrees(90);
                    break;
                case SKEncodedOrigin.LeftBottom:
                    canvas.Translate(0, altura);
                    canvas.RotateDegrees(270);
                    break;
                case SKEncodedOrigin.BottomRight:
                    canvas.Translate(largura, altura);
                    canvas.RotateDegrees(180);
                    break;
                case SKEncodedOrigin.TopRight:
                    canvas.Scale(-1, 1, bitmap.Width / 2f, bitmap.Height / 2f);
                    break;
                case SKEncodedOrigin.BottomLeft:
                    canvas.Scale(1, -1, bitmap.Width / 2f, bitmap.Height / 2f);
                    break;
                default:
                    resultado.Dispose();
                    return null;
            }

            canvas.DrawBitmap(bitmap, 0, 0);
            return resultado;
        }

        public static string GetPastaAssembly()
        {
            string local = Assembly.GetExecutingAssembly().Location;
            return local.Substring(0, local.LastIndexOf(@"\"));
        }

        public static string FormataURLR2(string imagem, string url)
        {
            if (string.IsNullOrEmpty(imagem))
            {
                return string.Empty;
            }

            return string.Format("{0}/{1}", url, imagem);
            //return string.Format("https://api.revendafacilsemijoias.com.br/Imagens/{0}", imagem);
        }

    }
}

