using System.Linq;
using System.Web.Mvc;
using trithucsach.Models;
using System.Data.Entity;

namespace trithucsach.Controllers
{
    public class BookController : Controller
    {
        private WebDocSachEntities db = new WebDocSachEntities();

        // 📚 Danh sách sách
        public ActionResult Index()
        {
            var books = db.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .Where(b => b.Status == "Active")
                .OrderByDescending(b => b.CreatedAt)
                .ToList();

            return View(books);
        }

        // 📖 Chi tiết sách
        public ActionResult Detail(int id)
        {
            var book = db.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .Include(b => b.Chapters)
                .FirstOrDefault(b => b.BookID == id && b.Status == "Active");

            if (book == null)
                return HttpNotFound();

            return View(book);
        }

        // 📘 Đọc chương
        public ActionResult Read(int id)
        {
            var chapter = db.Chapters
                .Include(c => c.Book)
                .Include(c => c.Comments.Select(cm => cm.User))
                .FirstOrDefault(c => c.ChapterID == id);

            if (chapter == null)
                return HttpNotFound();

            chapter.ViewCount = (chapter.ViewCount ?? 0) + 1;
            db.SaveChanges();

            return View(chapter);
        }
    }
}
