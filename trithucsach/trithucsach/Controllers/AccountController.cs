using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web.Mvc;
using trithucsach.Models;

namespace trithucsach.Controllers
{
    public class AccountController : Controller
    {
        private WebDocSachEntities db = new WebDocSachEntities();

        // ================== ĐĂNG KÝ ==================
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(User model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (db.Users.Any(u => u.Username == model.Username))
            {
                ViewBag.Error = "Tên đăng nhập đã tồn tại";
                return View(model);
            }

            model.PasswordHash = HashPassword(model.PasswordHash);
            model.Role = "User";
            model.Status = true;
            model.CreatedAt = DateTime.Now;

            db.Users.Add(model);
            db.SaveChanges();

            return RedirectToAction("Login");
        }

        // ================== ĐĂNG NHẬP ==================
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken] // GIỮ LẠI
        public ActionResult Login(string username, string password)
        {
            string hash = HashPassword(password);

            var user = db.Users.FirstOrDefault(u =>
                u.Username == username &&
                u.PasswordHash == hash &&
                u.Status == true);

            if (user == null)
            {
                ViewBag.Error = "Sai tài khoản hoặc mật khẩu";
                return View();
            }

            Session["UserID"] = user.UserID;
            Session["Username"] = user.Username;
            Session["Role"] = user.Role;
            Session["Avatar"] = user.Avatar;

            if (user.Role == "Admin")
                return RedirectToAction("Index", "HomeAdmin", new { area = "Admin" });

            return RedirectToAction("Index", "Home");
        }


        // ================== ĐĂNG XUẤT ==================
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon(); // hủy hẳn session
            return RedirectToAction("Login", "Account");
        }


        // ================== HASH PASSWORD ==================
        private string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }
    }
}
