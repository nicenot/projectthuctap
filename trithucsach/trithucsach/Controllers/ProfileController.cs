using System.Linq;
using System.Web.Mvc;
using trithucsach.Models;

namespace trithucsach.Controllers
{
    public class ProfileController : BaseUserController
    {
        WebDocSachEntities db = new WebDocSachEntities();

        // XEM HỒ SƠ
        public ActionResult Index()
        {
            int userId = (int)Session["UserID"];
            var user = db.Users.Find(userId);
            return View(user);
        }

        // FORM SỬA
        public ActionResult Edit()
        {
            int userId = (int)Session["UserID"];
            var user = db.Users.Find(userId);
            return View(user);
        }

        // LƯU SỬA
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(User model)
        {
            int userId = (int)Session["UserID"];
            var user = db.Users.Find(userId);

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.Avatar = model.Avatar;

            db.SaveChanges();

            // cập nhật lại avatar session
            Session["Avatar"] = user.Avatar;

            return RedirectToAction("Index");
        }
    }
}
