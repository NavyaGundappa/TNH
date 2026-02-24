using Microsoft.AspNetCore.Mvc;

namespace TNH_Web.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult Index()
        {
            return View();
        }
    }
}