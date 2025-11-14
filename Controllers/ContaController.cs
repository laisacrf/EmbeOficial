using Microsoft.AspNetCore.Mvc;
using CondominioApp.Models;
using login_e_cadastro.Models;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;

namespace CondominioApp.Controllers
{
    public class ContaController : Controller
    {
        // ===================== MEMÓRIA =====================
        private static List<ContaMensal> Contas = new();
        private static List<ClienteInadimplente> Inadimplentes = new();

        // ===================== TELA ÚNICA =====================
        public IActionResult Index()
        {
            AtualizarInadimplentes(); // Atualiza automaticamente
            var vm = new FinanceiroViewModel
            {
                Contas = Contas,
                Inadimplentes = Inadimplentes
            };

            return View(vm);
        }

        public IActionResult Inadimplencia()
        {
            AtualizarInadimplentes(); // Atualiza automaticamente
            var vm = new FinanceiroViewModel
            {
                Contas = Contas,
                Inadimplentes = Inadimplentes
            };

            return View(vm);
        }

        // ================== CONTAS MENSAIS ==================
        [HttpPost]
        public IActionResult AddConta([FromBody] ContaMensal conta)
        {
            if (conta == null)
                return Json(new { sucesso = false });

            conta.Id = Contas.Any() ? Contas.Max(c => c.Id) + 1 : 1;

            // ================= PIX CODE DEFAULT =================
            if (string.IsNullOrEmpty(conta.PixCodigo))
            {
                conta.PixCodigo = "00020126360014BR.GOV.BCB.PIX0114+55549963341285204000053039865802BR5925Laisa Schneider Espindola6009SAO PAULO62140510SHLljKlqzP6304B0FC";
            }

            Contas.Add(conta);
            return Json(new { sucesso = true });
        }

        [HttpPost]
        public IActionResult MarcarPago(int id)
        {
            var conta = Contas.FirstOrDefault(x => x.Id == id);
            if (conta == null)
                return Json(new { sucesso = false });

            conta.Pago = true;
            return Json(new { sucesso = true });
        }

        [HttpPost]
        public IActionResult DeleteConta(int id)
        {
            var conta = Contas.FirstOrDefault(x => x.Id == id);
            if (conta == null)
                return Json(new { sucesso = false });

            Contas.Remove(conta);
            return Json(new { sucesso = true });
        }

        // ==================== QR CODE =====================
        public IActionResult GerarQRCode(int id)
        {
            var conta = Contas.FirstOrDefault(c => c.Id == id);
            if (conta == null)
                return NotFound();

            using var qrGenerator = new QRCodeGenerator();
            var qrData = qrGenerator.CreateQrCode(conta.PixCodigo, QRCodeGenerator.ECCLevel.Q);
            using var qrCode = new QRCode(qrData);
            using Bitmap qrBitmap = qrCode.GetGraphic(20);

            using var ms = new MemoryStream();
            qrBitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);

            return File(ms.ToArray(), "image/png");
        }

        // ================== INADIMPLENTES AUTOMÁTICOS ==================
        private void AtualizarInadimplentes()
        {
            Inadimplentes.Clear();
            var hoje = DateTime.Today;

            foreach (var conta in Contas.Where(c => !c.Pago && c.Vencimento < hoje))
            {
                Inadimplentes.Add(new ClienteInadimplente
                {
                    Id = Inadimplentes.Any() ? Inadimplentes.Max(x => x.Id) + 1 : 1,
                    Nome = conta.Morador,
                    Vencimento = conta.Vencimento,
                    Valor = conta.Valor,
                    Atraso = (hoje - conta.Vencimento).Days,
                    Status = "Em cobrança"
                });
            }
        }
    }
}
