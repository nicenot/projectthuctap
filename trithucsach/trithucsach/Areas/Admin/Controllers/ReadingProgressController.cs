using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;
using trithucsach.Models;

namespace trithucsach.Areas.Admin.Controllers
{
    public class ReadingProgressController : BaseAdminController
    {
        private WebDocSachEntities db = new WebDocSachEntities();

        // 📝 Danh sách tiến độ đọc
        public ActionResult Index()
        {
            var progresses = db.ReadingProgresses.Include(r => r.User)
                                                 .Include(r => r.Book)
                                                 .Include(r => r.Chapter)
                                                 .OrderByDescending(r => r.LastReadAt)
                                                 .ToList();
            return View(progresses);
        }

        // 👁️ Chi tiết tiến độ đọc
        public ActionResult Details(int userId, int bookId)
        {
            var progress = db.ReadingProgresses.Include(r => r.User)
                                               .Include(r => r.Book)
                                               .Include(r => r.Chapter)
                                               .FirstOrDefault(r => r.UserID == userId && r.BookID == bookId);
            if (progress == null) return HttpNotFound();
            return View(progress);
        }

        // 🗑️ Xóa tiến độ đọc
        public ActionResult Delete(int userId, int bookId)
        {
            var progress = db.ReadingProgresses.Include(r => r.User)
                                               .Include(r => r.Book)
                                               .Include(r => r.Chapter)
                                               .FirstOrDefault(r => r.UserID == userId && r.BookID == bookId);
            if (progress == null) return HttpNotFound();
            return View(progress);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int userId, int bookId)
        {
            var progress = db.ReadingProgresses.Find(userId, bookId);
            db.ReadingProgresses.Remove(progress);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
