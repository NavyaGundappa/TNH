using Microsoft.AspNetCore.Mvc;

namespace TNH_Web.Controllers
{
    public class RadiologyController : Controller
    {
        // Single action method for all radiology pages
        [Route("radiology-scanning")]
        public ActionResult Index() 
        { 
            return View("radiology"); 
        }
        
        // Optional: You can still keep individual routes that redirect to anchors
        [Route("radiology-scanning/Abdomen-and-Pelvis-Scans")]
        public ActionResult AbdomenPelvis() 
        { 
            return RedirectToAction("Index", "Radiology", null, "abdomen-pelvis");
        }
        
        [Route("radiology-scanning/Breast-Scan")]
        public ActionResult BreastScan() 
        { 
            return RedirectToAction("Index", "Radiology", null, "breast");
        }
        
        [Route("radiology-scanning/Thyroid-Scan")]
        public ActionResult ThyroidScan() 
        { 
            return RedirectToAction("Index", "Radiology", null, "thyroid");
        }
        
        [Route("radiology-scanning/Limbs-Carotid-Doppler-Scan")]
        public ActionResult DopplerScan() 
        { 
            return RedirectToAction("Index", "Radiology", null, "doppler");
        }
        
        [Route("radiology-scanning/Newborn-Screening")]
        public ActionResult NewbornScreening() 
        { 
            return RedirectToAction("Index", "Radiology", null, "newborn");
        }
    }
}