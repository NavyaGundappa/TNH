using Microsoft.AspNetCore.Mvc;

using TNH_Web.Models;

namespace TNH_Web.Controllers
{
    public class AppointmentController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Index(AppointmentVM objAppointment)
        {
            Utility objUtility = new Utility();

            if (objAppointment == null)
                return View();
            if (!ModelState.IsValid)
                return View(objAppointment);
            //if (!(objUtility.ValidateCaptcha(objAppointment.StrCaptcha)))
            //{
            //    ViewBag.Status = 3;
            //    return View(objAppointment);
            //}

            //var mailContents = System.IO.File.ReadAllText(Server.MapPath(@"~/mailtext/appointment.html"));
            //mailContents = mailContents.Replace("#Name#", objAppointment.Name);
            //mailContents = mailContents.Replace("#Email#", objAppointment.Email);
            //mailContents = mailContents.Replace("#Mobile#", objAppointment.Phone);
            //mailContents = mailContents.Replace("#AppDate#", objAppointment.AppDate);
            //mailContents = mailContents.Replace("#AppTime#", objAppointment.AppTime);
            //mailContents = mailContents.Replace("#Msg#", objAppointment.Message);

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