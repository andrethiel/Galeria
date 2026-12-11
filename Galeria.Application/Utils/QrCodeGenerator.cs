using QRCoder;
using System;
using System.Collections.Generic;
using System.Text;

namespace Galeria.Application.Utils
{
    public static class QrCodeGenerator
    {
        public static string GenerateBase64(string content)
        {
            using var generator = new QRCodeGenerator();

            using var data = generator.CreateQrCode(
                content,
                QRCodeGenerator.ECCLevel.L
            );

            var png = new PngByteQRCode(data);

            var bytes = png.GetGraphic(10);

            return $"data:image/png;base64,{Convert.ToBase64String(bytes)}";
        }
    }
}
