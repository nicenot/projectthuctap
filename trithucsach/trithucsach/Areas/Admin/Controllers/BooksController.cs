using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using trithucsach.Models;

namespace trithucsach.Areas.Admin.Controllers
{
    public class BooksController : BaseAdminController
    {
        private WebDocSachEntities db = new WebDocSachEntities();

        // 📚 Danh sách sách
        public ActionResult Index()
        {
            var books = db.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .OrderByDescending(b => b.CreatedAt)
                .ToList();

            return View(books);
        }

        // 👁️ Chi tiết sách + chương
        public ActionResult Details(int id)
        {
            var book = db.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .Include(b => b.Chapters)
                .FirstOrDefault(b => b.BookID == id);

            if (book == null)
                return HttpNotFound();

            return View(book);
        }

        // ➕ Tạo sách
        public ActionResult Create()
        {
            ViewBag.AuthorID = new SelectList(db.Authors, "AuthorID", "AuthorName");
            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Book model)
        {
            if (ModelState.IsValid)
            {
                model.IsVIP = model.IsVIP ?? false; // ✅ FIX LỖI bool?
                model.Status = "Active";
                model.CreatedAt = DateTime.Now;

                db.Books.Add(model);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.AuthorID = new SelectList(db.Authors, "AuthorID", "AuthorName", model.AuthorID);
            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName", model.CategoryID);
            return View(model);
        }


        // ✏️ Sửa sách
        public ActionResult Edit(int id)
        {
            var book = db.Books.Find(id);
            if (book == null) return HttpNotFound();

            ViewBag.AuthorID = new SelectList(db.Authors, "AuthorID", "AuthorName", book.AuthorID);
            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName", book.CategoryID);
            return View(book);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Book model)
        {
            if (ModelState.IsValid)
            {
                model.IsVIP = model.IsVIP ?? false; // ✅ BẮT BUỘC

                db.Entry(model).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.AuthorID = new SelectList(db.Authors, "AuthorID", "AuthorName", model.AuthorID);
            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName", model.CategoryID);
            return View(model);
        }



        // 🗑️ Xóa sách
        public ActionResult Delete(int id)
        {
            var book = db.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .FirstOrDefault(b => b.BookID == id);

            if (book == null) return HttpNotFound();
            return View(book);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var book = db.Books.Find(id);
            if (book == null) return HttpNotFound();

            db.Books.Remove(book);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
