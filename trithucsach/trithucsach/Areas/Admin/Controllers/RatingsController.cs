using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;
using trithucsach.Models;

namespace trithucsach.Areas.Admin.Controllers
{
    public class RatingsController : BaseAdminController
    {
        private WebDocSachEntities db = new WebDocSachEntities();

        // 📝 Danh sách Rating
        public ActionResult Index()
        {
            var ratings = db.Ratings.Include(r => r.User)
                                    .Include(r => r.Book)
                                    .OrderByDescending(r => r.CreatedAt)
                                    .ToList();
            return View(ratings);
        }

        // 👁️ Chi tiết Rating
        public ActionResult Details(int id)
        {
            var rating = db.Ratings.Include(r => r.User)
                                   .Include(r => r.Book)
                                   .FirstOrDefault(r => r.RatingID == id);
            if (rating == null) return HttpNotFound();
            return View(rating);
        }

        // 🗑️ Xóa Rating
        public ActionResult Delete(int id)
        {
            var rating = db.Ratings.Include(r => r.User)
                                   .Include(r => r.Book)
                                   .FirstOrDefault(r => r.RatingID == id);
            if (rating == null) return HttpNotFound();
            return View(rating);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var rating = db.Ratings.Find(id);
            db.Ratings.Remove(rating);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
