using System.Linq;
using System.Web.Mvc;
using trithucsach.Models;
using System.Data.Entity;

namespace trithucsach.Areas.Admin.Controllers
{
    public class AuthorsController : BaseAdminController
    {
        private WebDocSachEntities db = new WebDocSachEntities();

        // 📚 Danh sách tác giả
        public ActionResult Index()
        {
            var authors = db.Authors.OrderBy(a => a.AuthorName).ToList();
            return View(authors);
        }

        // 👁️ Xem chi tiết tác giả
        public ActionResult Details(int id)
        {
            var author = db.Authors
                .Include(a => a.Books)
                .FirstOrDefault(a => a.AuthorID == id);

            if (author == null)
                return HttpNotFound();

            return View(author);
        }

        // ➕ Tạo tác giả mới
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Author model)
        {
            if (ModelState.IsValid)
            {
                db.Authors.Add(model);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // ✏️ Sửa tác giả
        public ActionResult Edit(int id)
        {
            var author = db.Authors.Find(id);
            if (author == null)
                return HttpNotFound();

            return View(author);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Author model)
        {
            if (ModelState.IsValid)
            {
                db.Entry(model).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Details", new { id = model.AuthorID });
            }
            return View(model);
        }

        // 🗑️ Xóa tác giả
        public ActionResult Delete(int id)
        {
            var author = db.Authors.Find(id);
            if (author == null)
                return HttpNotFound();
            return View(author);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var author = db.Authors.Find(id);
            if (author != null)
            {
                // Xóa tất cả sách của tác giả (nếu muốn) hoặc để ràng buộc FK
                // db.Books.RemoveRange(author.Books);

                db.Authors.Remove(author);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
