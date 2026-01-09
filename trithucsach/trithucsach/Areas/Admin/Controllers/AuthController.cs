using System.Linq;
using System.Web.Mvc;
using trithucsach.Models;

namespace trithucsach.Areas.Admin.Controllers
{
    public class AuthController : Controller
    {
        private WebDocSachEntities db = new WebDocSachEntities();

        // GET: Admin/Auth/Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: Admin/Auth/Login
        [HttpPost]
        public ActionResult Login(string username)
        {
            if (string.IsNullOrEmpty(username))
            {
                ViewBag.Error = "Vui lòng nhập tài khoản Admin";
                return View();
            }

            // ✅ CHỈ CHECK USERNAME + ROLE ADMIN
            var admin = db.Users.FirstOrDefault(x =>
                x.Username == username &&
                x.Role.Trim() == "Admin");

            if (admin == null)
            {
                ViewBag.Error = "Tài khoản không có quyền Admin";
                return View();
            }

            // 🔥 SET SESSION ADMIN
            Session["ADMIN_LOGIN"] = admin.UserID;
            Session["ADMIN_NAME"] = admin.FullName;

            // 👉 VÀO HOME ADMIN
            return RedirectToAction("Index", "HomeAdmin", new { area = "Admin" });
        }

        // 🚪 LOGOUT
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login", "Auth", new { area = "Admin" });
        }
    }
}
