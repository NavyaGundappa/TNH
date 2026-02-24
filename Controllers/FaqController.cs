using Microsoft.AspNetCore.Mvc;

namespace TNH_Web.Controllers
{
    public class FaqController : Controller
    {
        // GET: Faq
        public ActionResult Index()
        {
            return View();
        }
    }
}