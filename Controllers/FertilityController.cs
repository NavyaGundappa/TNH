using Microsoft.AspNetCore.Mvc;

namespace TNH_Web.Controllers
{
    public class FertilityController : Controller
    {
        // GET: Fertility
        public ActionResult Index() { return View(); }

        [Route("/Infertility/pre-conception-counselling")]
        public ActionResult FChallenge() { return View(); }
        [Route("Infertility/MHD-evaluation-management")]
        public ActionResult Fwindow() { return View(); }

        [Route("Infertility/intra-cytoplasmic-injection-icsi")]
        public ActionResult ICSI() { return View(); }
        [Route("Infertility/sexual-health")]
        public ActionResult IVF() { return View(); }
        [Route("Infertility/intra-uterine-insemination-iui")]
        public ActionResult IUI() { return View(); }
        [Route("/Infertility/follicular-study")]
        public ActionResult Ovulation() { return View(); }
        [Route("Infertility/fertility-workup")]
        public ActionResult Workup() { return View(); }
        [Route("Infertility/infertility-management")]
        public ActionResult Infertility() { return View(); }
        [Route("Infertility/frozen-embryo-transfer-fet")]
        public ActionResult FET() { return View(); }
        [Route("Infertility/covid-and-fertility")]
        public ActionResult Covid() { return View(); }


    }
}