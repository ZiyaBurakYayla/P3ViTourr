using Microsoft.AspNetCore.Mvc;
using System;
using System.Text;

namespace P3ViTourr.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.TotalTours = 22;
            ViewBag.ActiveBookings = 145;
            ViewBag.TotalRevenue = "₺345.500";
            ViewBag.PendingReviews = 8;

            return View();
        }

        [HttpGet]
        public IActionResult DownloadReport()
        {
            var builder = new StringBuilder();

            builder.AppendLine("Tur Adi;Kategori;Sure;Fiyat(TRY);Durum");

            builder.AppendLine("Klasik Italya Ruyasi;Kultur Turlari;7 Gun;42000;Aktif");
            builder.AppendLine("Maldivler Su Alti Dunyasi;Balayi Turlari;6 Gun;155000;Aktif");
            builder.AppendLine("Kapadokya Balon Macerasi;Doga ve Macera;3 Gun;14000;Tamamlandi");

            var preamble = Encoding.UTF8.GetPreamble();
            var data = Encoding.UTF8.GetBytes(builder.ToString());
            var fileBytes = new byte[preamble.Length + data.Length];
            Buffer.BlockCopy(preamble, 0, fileBytes, 0, preamble.Length);
            Buffer.BlockCopy(data, 0, fileBytes, preamble.Length, data.Length);

            string fileName = $"ViTour_Rapor_{DateTime.Now:yyyyMMdd}.csv";

            return File(fileBytes, "text/csv", fileName);
        }
    }
}