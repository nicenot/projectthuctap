using System.Linq;
using System.Web.Mvc;
using trithucsach.Models;

namespace trithucsach.Areas.Admin.Controllers
{
    public class HomeAdminController : BaseAdminController
    {
        private WebDocSachEntities db = new WebDocSachEntities();

        // 📊 Dashboard
        public ActionResult Index()
        {
            // Lấy tổng số
            ViewBag.TotalBooks = db.Books.Count();
            ViewBag.TotalAuthors = db.Authors.Count();
            ViewBag.TotalCategories = db.Categories.Count();
            ViewBag.TotalUsers = db.Users.Count();

            // Có thể lấy 5 sách mới nhất
            ViewBag.LatestBooks = db.Books
                .OrderByDescending(b => b.CreatedAt)
                .Take(5)
                .ToList();

            return View();
        }
    }
}
