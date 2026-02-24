using Microsoft.AspNetCore.Mvc;

namespace TNH_Web.Controllers
{
    public class LandingController : Controller
    {
        // GET: Landing
        public ActionResult Index()
        {
            return View();
        }
    }
}