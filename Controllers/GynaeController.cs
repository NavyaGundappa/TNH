using Microsoft.AspNetCore.Mvc;

namespace TNH_Web.Controllers
{
    public class GynaeController : Controller
    {
        [Route("womens-health")]
        public ActionResult Index() { return View(); }
        [Route("/pregnancy-care-delivery")]
        public ActionResult PregnancyCare() { return View(); }
        [Route("/miscarriage-abortion")]
        public ActionResult Abortion() { return View(); }
        [Route("/Gynecology")]
        public ActionResult Gynecology() { return View(); }
        [Route("/sustainable-menstrual-practices")]
        public ActionResult Smp() { return View(); }
        [Route("/adenomyosis")]
        public ActionResult Adenomyosis() { return View(); }
        [Route("/bartholin-cyst")]
        public ActionResult BartholinCyst() { return View(); }
        [Route("/pelvic-inflammatory-disease")]
        public ActionResult Pelvic() { return View(); }
        [Route("/3d-ultrasound-scan")]
        public ActionResult Ultrasound() { return View(); }
        [Route("/dilation-and-curettage")]
        public ActionResult DC() { return View(); }
        [Route("/menopause")]
        public ActionResult Menopause() { return View(); }
        [Route("/uterine-prolapse")]
        public ActionResult Prolapse() { return View(); }
        [Route("/family-planning-contraception")]
        public ActionResult FamilyPlanning() { return View(); }
        [Route("/urinary-incontinence")]
        public ActionResult UrinaryIncontinence() { return View(); }
        [Route("/urinary-infection")]
        public ActionResult UrinaryInfection() { return View(); }
        [Route("/paediatric-services")]
        public ActionResult paediatricservices() { return View(); }
        

    }
}