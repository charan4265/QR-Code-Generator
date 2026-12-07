using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QRCoder;
using static QRCoder.PayloadGenerator;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class QrCodeController : Controller
    {
        public ActionResult CreateQRCode()
        {
            return View(new QrCodeModel());
        }

        [HttpPost]
        public ActionResult CreateQRCode(QrCodeModel qrCodeModel)
        {
            // Step1 : Convert user entered URL/Text into QR payload format
            Payload payload = new Url(qrCodeModel.QRCodeText);

            // Step2 Create QR Code Generator object
            QRCodeGenerator codeGenerator = new QRCodeGenerator();

            // Step3 Generate QR code data from payload
            QRCodeData qrCodeData = codeGenerator.CreateQrCode(payload);

            // Step 4 Convert QR data into PNG image format
            QRCoder.PngByteQRCode pngByte = new PngByteQRCode(qrCodeData);

            // Step 5 Generate QR image as byte array
            var QrByte = pngByte.GetGraphic(22);

            string base64Url = Convert.ToBase64String(QrByte);
            qrCodeModel.QRImageUrl = "data:image/png;base64," + base64Url;
            return View("CreateQRCode", qrCodeModel);

        }
    }
}