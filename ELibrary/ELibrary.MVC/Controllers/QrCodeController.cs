using System;
using Microsoft.AspNetCore.Mvc;
using ELibrary.MVC.ViewModels;
using ELibrary_Services;

namespace ELibrary.MVC.Controllers
{
    public class QrCodeController : Controller
    {
        private readonly QrCodeService _qrService;

        public QrCodeController(QrCodeService qrService)
        {
            _qrService = qrService ?? throw new ArgumentNullException(nameof(qrService));
        }

        [HttpGet]
        public IActionResult Index()
        {
            // Views/QrCode/Generate.cshtml exists in the project, use that view name
            return View("Generate", new QrCodeVM());
        }

        // Allow GET so visiting the URL with a browser doesn't fail.
        [HttpGet]
        public IActionResult Generate()
        {
            return View("Generate", new QrCodeVM());
        }

        [HttpPost]
        public IActionResult Generate(QrCodeVM qrCodeVM)
        {
            if (qrCodeVM == null || string.IsNullOrWhiteSpace(qrCodeVM.Url))
            {
                qrCodeVM ??= new QrCodeVM();
                qrCodeVM.ErrorMessage = "Field URL required!";
                return View("Generate", qrCodeVM);
            }

            var result = _qrService.Generate(qrCodeVM.Url);

            // Map result back to ViewModel
            qrCodeVM.QrImageBase64 = result.QrImageBase64;
            qrCodeVM.SavedFilePath = result.SavedFilePath;
            qrCodeVM.ErrorMessage = result.ErrorMessage;

            return View("Generate", qrCodeVM);
        }
    }
}
