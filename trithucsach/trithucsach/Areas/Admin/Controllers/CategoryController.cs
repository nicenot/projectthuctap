using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using trithucsach.Models;

namespace trithucsach.Areas.Admin.Controllers
{
    public class CategoriesController : BaseAdminController
    {
        private WebDocSachEntities db = new WebDocSachEntities();

        // 📝 Danh sách danh mục
        public ActionResult Index()
        {
            var categories = db.Categories.OrderBy(c => c.CategoryName).ToList();
            return View(categories);
        }

        // 👁️ Chi tiết danh mục
        public ActionResult Details(int id)
        {
            var category = db.Categories.Find(id);
            if (category == null) return HttpNotFound();

            return View(category);
        }

        // ➕ Tạo danh mục mới
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Category model)
        {
            if (ModelState.IsValid)
            {
                db.Categories.Add(model);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // ✏️ Sửa danh mục
        public ActionResult Edit(int id)
        {
            var category = db.Categories.Find(id);
            if (category == null) return HttpNotFound();
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Category model)
        {
            if (ModelState.IsValid)
            {
                db.Entry(model).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // 🗑️ Xóa danh mục
        public ActionResult Delete(int id)
        {
            var category = db.Categories.Find(id);
            if (category == null) return HttpNotFound();
            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var category = db.Categories.Find(id);
            db.Categories.Remove(category);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
