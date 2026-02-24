using Microsoft.AspNetCore.Mvc;

namespace TNH_Web.Controllers
{
    public class UltrasoundController : Controller
    {
        // Single action method for the main gynae ultrasound page
        [Route("gynae-ultrasound")]
        public ActionResult Index() 
        { 
            return View("gynaeultrasound"); // Assuming your main view is named "gynaeultrasound.cshtml"
        }
        
        // Individual routes that redirect to the main page with anchors
        [Route("gynae-ultrasound/pelvin-scanning")]
        public ActionResult PelvinScanning() 
        { 
            return RedirectToAction("Index", "Ultrasound", null, "pelvin-scanning");
        }
        
        [Route("gynae-ultrasound/uterus-3d-scan")]
        public ActionResult Uterus3dScan() 
        { 
            return RedirectToAction("Index", "Ultrasound", null, "uterus-3d-scan");
        }
        
        [Route("gynae-ultrasound/follicular-study")]
        public ActionResult FollicularStudy() 
        { 
            return RedirectToAction("Index", "Ultrasound", null, "follicular-study");
        }
    }
}