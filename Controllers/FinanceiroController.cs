using Microsoft.AspNetCore.Mvc;
using CondominioApp.Models;
using QRCoder;   // Pacote NuGet QRCoder
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using CondominioApp.Context;

namespace CondominioApp.Controllers
{
    public class FinanceiroController : Controller
    {
        private readonly CondominioContext _context;

        public FinanceiroController(CondominioContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var contas = _context.ContasMensais.ToList();
            return View(contas);
        }

        // Gerar QR Code PIX
        public IActionResult GerarQRCode(int id)
        {
            var conta = _context.ContasMensais.Find(id);
            if (conta == null) return NotFound();

            // Aqui você pode montar o código PIX real conforme padrão que passou
            string pixString = string.IsNullOrEmpty(conta.PixCodigo)
                ? $"00020126360014BR.GOV.BCB.PIX0114{conta.PixId}5204000053039865802BR5925{conta.Morador}6009SAO PAULO62140510SHLljKlqzP6304B0FC"
                : conta.PixCodigo;

            using (var qrGenerator = new QRCodeGenerator())
            using (var qrCodeData = qrGenerator.CreateQrCode(pixString, QRCodeGenerator.ECCLevel.Q))
            using (var qrCode = new QRCode(qrCodeData))
            using (var bitmap = qrCode.GetGraphic(20))
            using (var stream = new MemoryStream())
            {
                bitmap.Save(stream, ImageFormat.Png);
                return File(stream.ToArray(), "image/png");
            }
        }

        // Marcar como pago
        [HttpPost]
        public IActionResult MarcarPago(int id)
        {
            var conta = _context.ContasMensais.Find(id);
            if (conta == null) return NotFound();

            conta.Pago = true;
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
