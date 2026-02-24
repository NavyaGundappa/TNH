using Microsoft.AspNetCore.Mvc;
using TNH_Web.Models;

namespace TNH_Web.Controllers
{
    public class CaptchaController : Controller
    {
        // GET: Captcha
        public ActionResult Index()
        {
            Utility utility = new Utility();

            // utility.CreateCaptcha() now returns a byte array (image data)
            // It also saves the text to the session internally.
            return File(utility.CreateCaptcha(), "image/jpeg");
        }
    }
}