using System.Web.Mvc;
using System.Web.Routing;

namespace trithucsach.Controllers
{
    public class BaseUserController : Controller
    {
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            // CHECK ĐÚNG SESSION BẠN ĐANG DÙNG
            if (Session["UserID"] == null)
            {
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(new
                    {
                        controller = "Account",
                        action = "Login"
                    })
                );
                return;
            }

            base.OnActionExecuting(filterContext);
        }
    }
}
