using System;
using System.Linq;
using System.Web.Mvc;
using trithucsach.Models;

public class FavoriteController : Controller
{
    private WebDocSachEntities db = new WebDocSachEntities();

    public ActionResult Add(int bookId)
    {
        if (Session["UserID"] == null)
            return RedirectToAction("Login", "Account");

        int userId = (int)Session["UserID"];

        bool exists = db.Favorites.Any(f => f.BookID == bookId && f.UserID == userId);
        if (!exists)
        {
            db.Favorites.Add(new Favorite
            {
                BookID = bookId,
                UserID = userId,
                CreatedAt = DateTime.Now
            });
            db.SaveChanges();
        }

        return RedirectToAction("Detail", "Book", new { id = bookId });
    }
}
