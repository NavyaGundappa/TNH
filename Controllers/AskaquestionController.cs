using Microsoft.AspNetCore.Mvc;

using TNH_Web.Models;

namespace TNH_Web.Controllers
{
    public class AskaquestionController : Controller
    {
        // GET: Askaquestion
        [Route("ask-a-question")]
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        [Route("ask-a-question")]
        public ActionResult Index(ContactVM contactVM)
        {
            Utility objUtility = new Utility();

            if (contactVM == null)
                return View();
            if (!ModelState.IsValid)
                return View(contactVM);
            //if (!(objUtility.ValidateCaptcha(contactVM.StrCaptcha)))
            //{
            //    ViewBag.Status = 3;
            //    return View(contactVM);
            //}

            //var mailContents = System.IO.File.ReadAllText(Server.MapPath(@"~/mailtext/contact.html"));
            //mailContents = mailContents.Replace("#Name#", contactVM.Name);
            //mailContents = mailContents.Replace("#Email#", contactVM.Email);
            //mailContents = mailContents.Replace("#Mobile#", contactVM.Mobile);
            //mailContents = mailContents.Replace("#Msg#", contactVM.Message);

            bool flag = true;
            //bool flag = objUtility.SendEmail(ConfigurationManager.AppSettings["FromMail"],
            //     ConfigurationManager.AppSettings["ToMail"],
            //     ConfigurationManager.AppSettings["SMTP"],
            //     ConfigurationManager.AppSettings["Password"],
            //      Convert.ToInt32(ConfigurationManager.AppSettings["PORT"]),
            //     "Appointment Booking",
            //     mailContents);
            if (flag)
            {
                ViewBag.Status = 1;
                ModelState.Clear();
            }
            else
            {
                ViewBag.Status = 2;
            }
            return View();
        }
    }
}