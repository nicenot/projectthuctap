using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using trithucsach.Models;

namespace trithucsach.Areas.Admin.Controllers
{
    public class UsersController : BaseAdminController
    {
        private WebDocSachEntities db = new WebDocSachEntities();

        // 📝 Danh sách người dùng
        public ActionResult Index()
        {
            var users = db.Users.OrderByDescending(u => u.CreatedAt).ToList();
            return View(users);
        }

        // 👁️ Chi tiết người dùng
        public ActionResult Details(int id)
        {
            var user = db.Users.Find(id);
            if (user == null)
                return HttpNotFound();

            // Đảm bảo Status không null
            if (user.Status == null)
                user.Status = true;

            return View(user);
        }

        // ➕ Tạo người dùng mới
        public ActionResult Create()
        {
            var model = new User();
            model.Status = true; // mặc định Active
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(User model)
        {
            if (ModelState.IsValid)
            {
                model.Status = model.Status ?? true;
                model.CreatedAt = DateTime.Now;

                // Mặc định password nếu để trống
                if (string.IsNullOrEmpty(model.PasswordHash))
                    model.PasswordHash = "123456";

                db.Users.Add(model);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // ✏️ Sửa người dùng
        public ActionResult Edit(int id)
        {
            var user = db.Users.Find(id);
            if (user == null) return HttpNotFound();

            if (user.Status == null)
                user.Status = true;

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(User model)
        {
            if (ModelState.IsValid)
            {
                var userInDb = db.Users.Find(model.UserID);
                if (userInDb == null) return HttpNotFound();

                userInDb.FullName = model.FullName;
                userInDb.Email = model.Email;
                userInDb.Username = model.Username;
                userInDb.Role = model.Role;
                userInDb.Status = model.Status ?? true;

                if (!string.IsNullOrEmpty(model.PasswordHash))
                    userInDb.PasswordHash = model.PasswordHash;

                db.Entry(userInDb).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // 🗑️ Xóa người dùng
        public ActionResult Delete(int id)
        {
            var user = db.Users.Find(id);
            if (user == null) return HttpNotFound();

            if (user.Status == null)
                user.Status = true;

            return View(user);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var user = db.Users.Find(id);
            db.Users.Remove(user);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
