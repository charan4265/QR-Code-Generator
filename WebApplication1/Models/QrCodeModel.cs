using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication1.Models
{
    public class QrCodeModel
    {
        // Stores text entered by the user
        public string  QRCodeText  { get; set; }

        // Stores generated QR Code image path/Base64 string
        public string QRImageUrl { get; set; }
    }
}