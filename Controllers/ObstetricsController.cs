using Microsoft.AspNetCore.Mvc;

namespace TNH_Web.Controllers
{
    public class ObstetricController : Controller
    {
        // Single action method for the main obstetrics page
        [Route("obstetric-scanning")]
        public ActionResult Index() 
        { 
            return View("obstetric"); // Assuming your main view is named "obstetric.cshtml"
        }
        
        // Individual routes that redirect to the main page with anchors
        [Route("obstetric-scanning/dating")]
        public ActionResult Dating() 
        { 
            return RedirectToAction("Index", "Obstetric", null, "dating");
        }

        [Route("obstetric-scanning/first-trimester")]
        public ActionResult FirstTrimester() 
        { 
            return RedirectToAction("Index", "Obstetric", null, "first-trimester");
        }

        [Route("obstetric-scanning/genetic-sonogram")]
        public ActionResult GeneticSonogram() 
        { 
            return RedirectToAction("Index", "Obstetric", null, "genetic-sonogram");
        }

        [Route("obstetric-scanning/anomaly-scan")]
        public ActionResult AnomalyScan() 
        { 
            return RedirectToAction("Index", "Obstetric", null, "anomaly-scan");
        }

        [Route("obstetric-scanning/fetal-echo")]
        public ActionResult FetalEcho() 
        { 
            return RedirectToAction("Index", "Obstetric", null, "fetal-echo");
        }

        [Route("obstetric-scanning/neurosonogram")]
        public ActionResult Neurosonogram() 
        { 
            return RedirectToAction("Index", "Obstetric", null, "neurosonogram");
        }

        [Route("obstetric-scanning/growth-scan")]
        public ActionResult GrowthScan() 
        { 
            return RedirectToAction("Index", "Obstetric", null, "growth-scan");
        }

        [Route("obstetric-scanning/fetal-doppler")]
        public ActionResult FetalDoppler() 
        { 
            return RedirectToAction("Index", "Obstetric", null, "fetal-doppler");
        }

        [Route("obstetric-scanning/rh-negative")]
        public ActionResult RhNegative() 
        { 
            return RedirectToAction("Index", "Obstetric", null, "rh-negative");
        }

        [Route("obstetric-scanning/twin-pregnancy")]
        public ActionResult TwinPregnancy() 
        { 
            return RedirectToAction("Index", "Obstetric", null, "twin-pregnancy");
        }

        [Route("obstetric-scanning/high-risk-pregnancies-monitoring")]
        public ActionResult HighRiskPregnanciesMonitoring() 
        { 
            return RedirectToAction("Index", "Obstetric", null, "high-risk-pregnancies");
        }
        
        [Route("obstetric-scanning/fetal-3d")]
        public ActionResult Fetal3d() 
        { 
            return RedirectToAction("Index", "Obstetric", null, "fetal-3d");
        }
        
        [Route("obstetric-scanning/genetic-counselling")]
        public ActionResult GeneticCounselling() 
        { 
            return RedirectToAction("Index", "Obstetric", null, "genetic-counselling");
        }
        
        [Route("obstetric-scanning/noninvasive")]
        public ActionResult Noninvasive() 
        { 
            return RedirectToAction("Index", "Obstetric", null, "noninvasive");
        }
    }
}