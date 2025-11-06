using System;
using System.IO;
using System.Drawing;
using QRCoder;
//using Microsoft.AspNetCore.Hosting;
//using QRCoder;
namespace ELibrary_Services
{
    public class QrCodeResult
    {
        public string Url { get; set; } = string.Empty;
        public string? QrImageBase64 { get; set; }
        public string? SavedFilePath { get; set; }
        public string? FileName { get; set; }
        public string? ErrorMessage { get; set; }
    }

    public class QrCodeService
    {

        //public QrCodeService(IWebHostEnvironment env)
        //{
        //    _env = env ?? throw new ArgumentNullException(nameof(env));
        //}

        /// <summary>
        /// Generate a QR code image for the provided URL.
        /// Returns a QrCodeResult with Base64 image, saved file path, file name or an ErrorMessage on failure.
        /// </summary>
        public QrCodeResult Generate(string url)
        {
            var result = new QrCodeResult();

            if (string.IsNullOrWhiteSpace(url))
            {
                result.ErrorMessage = "URL is required.";
                return result;
            }

            // Ensure scheme
            if (!url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                url = "https://" + url;
            }

            result.Url = url;

            // Folder: wwwroot/qrcodes
            string qrFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "qrcodes");
            
            if (!Directory.Exists(qrFolder))
            {
                Directory.CreateDirectory(qrFolder);
            }

            try
            {
                using var qrGenerator = new QRCodeGenerator();
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);
                using var qrCode = new QRCode(qrCodeData);
                using Bitmap qrBitmap = qrCode.GetGraphic(20);

                // File name based on timestamp
                string fileName = $"qr_{DateTime.Now:yyyyMMddHHmmssfff}.png";
                string filePath = Path.Combine(qrFolder, fileName);

                // Save to disk
                qrBitmap.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);

                // Also provide Base64 for immediate display
                using var ms = new MemoryStream();
                qrBitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                result.QrImageBase64 = $"data:image/png;base64,{Convert.ToBase64String(ms.ToArray())}";

                // Public path for saved file
                result.SavedFilePath = $"/qrcodes/{fileName}";
                result.FileName = fileName;

                return result;
            }
            catch (Exception ex)
            {
                result.ErrorMessage = "Failed to generate/save QR code: " + ex.Message;
                return result;
            }
        }
    }
}