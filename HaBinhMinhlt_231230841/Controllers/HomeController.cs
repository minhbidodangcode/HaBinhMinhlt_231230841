using System.Diagnostics;
using HaBinhMinhlt_231230841.Models;
using Microsoft.AspNetCore.Mvc;

namespace HaBinhMinhlt_231230841.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly BookShopContext _db;

        public HomeController(BookShopContext _context,ILogger<HomeController> logger)
        {
            _db = _context;
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public JsonResult LoadLoaiHang()
        {
            var loaiHangs = _db.Categories.ToList();
            return Json(loaiHangs);
        }

        public JsonResult LoadSanPhamByGia()
        {
            var sanPhams = _db.Products.Where(x => x.ProductPrice >= 10).ToList();
            return Json(sanPhams);
        }
    }
}
