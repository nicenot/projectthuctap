using System.Web.Mvc;

namespace trithucsach.Areas.Admin.Controllers
{
    public class BaseAdminController : Controller
    {
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (Session["ADMIN_LOGIN"] == null)
            {
                filterContext.Result = new RedirectToRouteResult(
                    new System.Web.Routing.RouteValueDictionary(
                        new
                        {
                            area = "Admin",
                            controller = "Auth",
                            action = "Login"
                        }
                    )
                );
            }

            base.OnActionExecuting(filterContext);
        }
    }
}
