using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;
using trithucsach.Models;

namespace trithucsach.Areas.Admin.Controllers
{
    public class FavoritesController : BaseAdminController
    {
        private WebDocSachEntities db = new WebDocSachEntities();

        // 📝 Danh sách Favorite
        public ActionResult Index()
        {
            var favorites = db.Favorites.Include(f => f.User)
                                        .Include(f => f.Book)
                                        .OrderByDescending(f => f.CreatedAt)
                                        .ToList();
            return View(favorites);
        }

        // 👁️ Chi tiết Favorite
        public ActionResult Details(int userId, int bookId)
        {
            var fav = db.Favorites.Include(f => f.User)
                                  .Include(f => f.Book)
                                  .FirstOrDefault(f => f.UserID == userId && f.BookID == bookId);
            if (fav == null) return HttpNotFound();
            return View(fav);
        }

        // 🗑️ Xóa Favorite
        public ActionResult Delete(int userId, int bookId)
        {
            var fav = db.Favorites.Include(f => f.User)
                                  .Include(f => f.Book)
                                  .FirstOrDefault(f => f.UserID == userId && f.BookID == bookId);
            if (fav == null) return HttpNotFound();
            return View(fav);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int userId, int bookId)
        {
            var fav = db.Favorites.Find(userId, bookId);
            db.Favorites.Remove(fav);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
