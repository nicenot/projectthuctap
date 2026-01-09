using System;
using System.Linq;
using System.Web.Mvc;
using trithucsach.Controllers;
using trithucsach.Models;

public class CommentController : BaseUserController
{
    WebDocSachEntities db = new WebDocSachEntities();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Add(int chapterId, string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return RedirectToAction("Read", "Book", new { id = chapterId });
        }

        var comment = new Comment
        {
            ChapterID = chapterId,
            UserID = (int)Session["UserID"],
            Content = content,
            CreatedAt = DateTime.Now
        };

        db.Comments.Add(comment);
        db.SaveChanges();

        return RedirectToAction("Read", "Book", new { id = chapterId });
    }
}
