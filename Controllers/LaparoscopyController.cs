using Microsoft.AspNetCore.Mvc;

namespace TNH_Web.Controllers
{
    public class LaparoscopyController : Controller
    {
        // GET: Laparoscopy
        public ActionResult Index() { return View(); }
        [Route("gynaelaparoscopy/diagnostic-laparoscopy-surgery")]
        public ActionResult DLaparoscopy() { return View(); }
        [Route("gynaelaparoscopy/evaluation-of-infertility")]
        public ActionResult evaluation() { return View(); }
        [Route("gynaelaparoscopy/laparoscopic-sterilization")]
        public ActionResult Sterilization() { return View(); }
        [Route("gynaelaparoscopy/ectopic-pregnancy")]
        public ActionResult Ectopic() { return View(); }
        [Route("gynaelaparoscopy/endometriosis")]
        public ActionResult Endometriosis() { return View(); }
        [Route("gynaelaparoscopy/fibroid-uterus")]
        public ActionResult Fibroid() { return View(); }
        [Route("gynaelaparoscopy/dermoid-cyst")]
        public ActionResult DCyst() { return View(); }
        [Route("gynaelaparoscopy/ovarian-cyst")]
        public ActionResult OCyst() { return View(); }
        [Route("gynaelaparoscopy/ovarian-torsion")]
        public ActionResult Torsion() { return View(); }
        [Route("gynaelaparoscopy/tubal-ligation")]
        public ActionResult TubalRc() { return View(); }
        [Route("gynaelaparoscopy/uterine-septa")]
        public ActionResult UterineSepta() { return View(); }
        [Route("gynaelaparoscopy/uterine-polyps")]
        public ActionResult UterinePolyps() { return View(); }
        [Route("gynaelaparoscopy/laparoscopic-hysteroscopy")]
        public ActionResult Hysterectomy() { return View(); }
        [Route("gynaelaparoscopy/laparoscopic-myomectomy")]
        public ActionResult Myomectomy() { return View(); }
        [Route("gynaelaparoscopy/total-laparoscopic-hysterectomy")]
        public ActionResult Hysterectomy1() { return View(); }
        [Route("gynaelaparoscopy/adnexal-mass")]
        public ActionResult AdnexalMass() { return View(); }
        [Route("gynaelaparoscopy/complicated-laparoscopy")]
        public ActionResult CompLaparoscopy() { return View(); }
    }
}