using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using trithucsach.Models;

namespace trithucsach.Areas.Admin.Controllers
{
    public class ChaptersController : BaseAdminController
    {
        private WebDocSachEntities db = new WebDocSachEntities();

        // 📝 Danh sách Chapter
        public ActionResult Index()
        {
            var chapters = db.Chapters.Include(c => c.Book)
                                      .OrderBy(c => c.BookID)
                                      .ThenBy(c => c.ChapterNumber)
                                      .ToList();
            return View(chapters);
        }

        // 👁️ Chi tiết Chapter
        public ActionResult Details(int id)
        {
            var chapter = db.Chapters.Include(c => c.Book)
                                     .FirstOrDefault(c => c.ChapterID == id);
            if (chapter == null) return HttpNotFound();
            return View(chapter);
        }

        // ➕ Tạo Chapter
        public ActionResult Create()
        {
            ViewBag.BookID = new SelectList(db.Books, "BookID", "Title");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Chapter model)
        {
            if (ModelState.IsValid)
            {
                model.CreatedAt = DateTime.Now;
                db.Chapters.Add(model);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.BookID = new SelectList(db.Books, "BookID", "Title", model.BookID);
            return View(model);
        }

        // ✏️ Sửa Chapter
        public ActionResult Edit(int id)
        {
            var chapter = db.Chapters.Find(id);
            if (chapter == null) return HttpNotFound();
            ViewBag.BookID = new SelectList(db.Books, "BookID", "Title", chapter.BookID);
            return View(chapter);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Chapter model)
        {
            if (ModelState.IsValid)
            {
                db.Entry(model).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.BookID = new SelectList(db.Books, "BookID", "Title", model.BookID);
            return View(model);
        }

        // 🗑️ Xóa Chapter
        public ActionResult Delete(int id)
        {
            var chapter = db.Chapters.Include(c => c.Book).FirstOrDefault(c => c.ChapterID == id);
            if (chapter == null) return HttpNotFound();
            return View(chapter);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var chapter = db.Chapters.Find(id);
            db.Chapters.Remove(chapter);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
