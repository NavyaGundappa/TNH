using Microsoft.AspNetCore.Mvc;

namespace TNH_Web.Controllers
{
    public class PregnancyController : Controller
    {
        [Route("paediatricservices")]
        public ActionResult Index() { return View(); }
        [Route("paediatricservices/pre-conceptional-care")]
        public ActionResult ConceptionalCare() { return View(); }
        [Route("paediatricservices/post-pregnancy-care")]
        public ActionResult PostPregnancyCare() { return View(); }
        [Route("paediatricservices/high-risk-pregnancy")]
        public ActionResult HPregnancyCare() { return View(); }
        [Route("paediatricservices/diabetes-in-pregnancy")]
        public ActionResult DPregnancy() { return View(); }
        [Route("paediatricservices/normal-delivery")]
        public ActionResult NormalDelivery() { return View(); }
        [Route("paediatricservices/caesarean-delivery")]
        public ActionResult CDelivery() { return View(); }
        [Route("paediatricservices/covid-safe-pregnancy-care")]
        public ActionResult CovidSafe() { return View(); }
        [Route("paediatricservices/normal-delivery-after-cearean-section-vbac")]
        public ActionResult VBAC() { return View(); }
        [Route("paediatricservices/yoga-exercise-diet")]
        public ActionResult YogaExercise() { return View(); }
    }
}