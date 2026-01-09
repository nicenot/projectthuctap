using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;
using trithucsach.Models;

namespace trithucsach.Areas.Admin.Controllers
{
    public class CommentsController : BaseAdminController
    {
        private WebDocSachEntities db = new WebDocSachEntities();

        // 📝 Danh sách Comment
        public ActionResult Index()
        {
            var comments = db.Comments.Include(c => c.User)
                                      .Include(c => c.Chapter)
                                      .OrderByDescending(c => c.CreatedAt)
                                      .ToList();
            return View(comments);
        }

        // 👁️ Chi tiết Comment
        public ActionResult Details(int id)
        {
            var comment = db.Comments.Include(c => c.User)
                                     .Include(c => c.Chapter)
                                     .FirstOrDefault(c => c.CommentID == id);
            if (comment == null) return HttpNotFound();
            return View(comment);
        }

        // 🗑️ Xóa Comment
        public ActionResult Delete(int id)
        {
            var comment = db.Comments.Include(c => c.User)
                                     .Include(c => c.Chapter)
                                     .FirstOrDefault(c => c.CommentID == id);
            if (comment == null) return HttpNotFound();
            return View(comment);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var comment = db.Comments.Find(id);
            db.Comments.Remove(comment);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
