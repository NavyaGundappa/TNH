using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using TNH_Web.Models;

namespace TNH_Web.Controllers
{
    public class DoctorsController : Controller
    {
        // GET: Doctors
        public ActionResult Index()
        {
            return View();
        }

        // The Details method MUST be inside the DoctorsController class
        public IActionResult Details(string id)
        {
            var doctor = GetDoctorData().FirstOrDefault(d => d.Id.ToLower() == id.ToLower());

            if (doctor == null)
            {
                return NotFound();
            }

            return View(doctor);
        }

        // Helper method to provide data for each doctor
        private List<DoctorProfile> GetDoctorData()
        {
            return new List<DoctorProfile>
            {
                // Obstetrics & Gynaecology
                new DoctorProfile
                {
                    Id = "santosh",
                    Name = "Dr. Santosh Kulkarni",
                    Qualification = "DGO, DNB",
                    Department = "Obstetrics & Gynaecology",
                    ImagePath = "/img/doctors/Doctors-Gynae/Dr.Santosh Kulkarni.png",
                    Specialization = "Gynaec Laparoscopy, Infertility, High Risk Pregnancies",
                    Experience = "15+ Years",
                    Languages = "English, Hindi, Kannada, Marathi",
                    Bio = "Experienced gynaecologist with special interest in laparoscopic surgeries and infertility management.",
                    Interests = new List<string> { "Minimal Access Surgery", "Fertility Treatment", "High-Risk Pregnancy Care" }
                },
                new DoctorProfile
                {
                    Id = "bharati",
                    Name = "Dr. Bharati Korlhalli",
                    Qualification = "DGO, DHA",
                    Department = "Obstetrics & Gynaecology",
                    ImagePath = "/img/doctors/Doctors-Gynae/Dr. Bharati Korlhalli..png",
                    Specialization = "Director, Consulting Gynaecologist",
                    Experience = "20+ Years",
                    Languages = "English, Hindi, Kannada, Marathi",
                    Bio = "Director and senior consultant with expertise in all aspects of obstetrics and gynaecology.",
                    Interests = new List<string> { "Women's Health", "Preventive Care", "Advanced Gynaecological Procedures" }
                },
                new DoctorProfile
                {
                    Id = "shridhar",
                    Name = "Dr. Shridhar Pujar",
                    Qualification = "MD",
                    Department = "Obstetrics & Gynaecology",
                    ImagePath = "/img/doctors/Doctors-Gynae/Dr.Shridhar Pujar.png",
                    Specialization = "Gynaecologist",
                    Experience = "12+ Years",
                    Languages = "English, Hindi, Kannada",
                    Bio = "Skilled gynaecologist with expertise in routine and complex obstetric cases.",
                    Interests = new List<string> { "Normal & High-Risk Deliveries", "Gynaecological Surgeries", "Postpartum Care" }
                },
                new DoctorProfile
                {
                    Id = "aishwarya",
                    Name = "Dr. Aishwarya Hunashyal",
                    Qualification = "MBBS, MS, DNB",
                    Department = "Obstetrics & Gynaecology",
                    ImagePath = "/img/doctors/Doctors-Gynae/Dr. Aishwarya Hunashyal.png",
                    Specialization = "Consulting Gynaecologist",
                    Experience = "8+ Years",
                    Languages = "English, Hindi, Kannada, Marathi",
                    Bio = "Young and dynamic gynaecologist trained in modern obstetric practices.",
                    Interests = new List<string> { "Adolescent Gynaecology", "Menstrual Disorders", "Family Planning" }
                },

                // Anesthesia Department
                new DoctorProfile
                {
                    Id = "sudhindra",
                    Name = "Dr. Sudhindra T Kalkeri",
                    Qualification = "MD, DA",
                    Department = "Anesthesia",
                    ImagePath = "/img/doctors/Anesthesia/Dr. Sudhindra T Kalkeri (Anesth).png",
                    Specialization = "Anaesthesiologist",
                    Experience = "18+ Years",
                    Languages = "English, Hindi, Kannada",
                    Bio = "Senior anaesthesiologist specializing in obstetric and gynaecological anesthesia.",
                    Interests = new List<string> { "Obstetric Anesthesia", "Pain Management", "Critical Care" }
                },
                new DoctorProfile
                {
                    Id = "omkar",
                    Name = "Dr. Omkar Patil",
                    Qualification = "MBBS, MD, DNB, Anesthesiology",
                    Department = "Anesthesia & Critical Care",
                    ImagePath = "/img/doctors/Dr-Omkar-Patil.png",
                    Specialization = "Anesthesia & Critical Care",
                    Experience = "10+ Years",
                    Languages = "English, Hindi, Kannada, Marathi",
                    Bio = "Specialist in anesthesia and critical care with focus on surgical patient safety.",
                    Interests = new List<string> { "Critical Care", "Postoperative Pain Management", "Patient Monitoring" }
                },
                new DoctorProfile
                {
                    Id = "shivakumar",
                    Name = "Dr. Shivakumar Kumbar",
                    Qualification = "MBBS, DA, LLM",
                    Department = "Anesthesia",
                    ImagePath = "/img/doctors/Dr-Shivakumar-Kumbar.png",
                    Specialization = "Anaesthesiologist",
                    Experience = "15+ Years",
                    Languages = "English, Hindi, Kannada",
                    Bio = "Experienced anaesthesiologist with additional expertise in medical law.",
                    Interests = new List<string> { "General Anesthesia", "Regional Anesthesia", "Medical Ethics" }
                },

                // Fetal Medicine & Radiology
                new DoctorProfile
                {
                    Id = "varsha",
                    Name = "Dr. Varsha Kirasur",
                    Qualification = "MS (Obstetrics & Gynaecology)",
                    Department = "Fetal Medicine",
                    ImagePath = "/img/doctors/USG/Dr.Varsha Kirasur.png",
                    Specialization = "Fetal Medicine Specialist",
                    Experience = "10+ Years",
                    Languages = "English, Hindi, Kannada",
                    Bio = "Specialist in fetal medicine and high-resolution ultrasound.",
                    Interests = new List<string> { "Fetal Anomaly Scans", "Doppler Studies", "Genetic Counseling" }
                },
                new DoctorProfile
                {
                    Id = "gururaj",
                    Name = "Dr. Gururaj Bangari",
                    Qualification = "DNB Radiology",
                    Department = "Radiology",
                    ImagePath = "/img/doctors/USG/Dr. Gururaj Bangari.jpeg",
                    Specialization = "Radiologist",
                    Experience = "12+ Years",
                    Languages = "English, Hindi, Kannada",
                    Bio = "Expert radiologist with focus on obstetric and gynaecological imaging.",
                    Interests = new List<string> { "Obstetric Ultrasound", "3D/4D Imaging", "Interventional Radiology" }
                },

                // Pediatrics Department
                new DoctorProfile
                {
                    Id = "shrikant",
                    Name = "Dr. Shrikant Pai",
                    Qualification = "MD, DCH, DNB(Ped)",
                    Department = "Pediatrics",
                    ImagePath = "/img/doctors/Paed/Dr. Shrikant Pai (Paed).png",
                    Specialization = "Pediatrician",
                    Experience = "25+ Years",
                    Languages = "English, Hindi, Kannada, Marathi",
                    Bio = "Senior pediatrician with extensive experience in neonatal and child care.",
                    Interests = new List<string> { "Neonatology", "Vaccination", "Child Development" }
                },
                new DoctorProfile
                {
                    Id = "gopalkrishna",
                    Name = "Dr. Gopalkrishna Shanbhag",
                    Qualification = "MBBS, MD, DNB(Ped)",
                    Department = "Pediatrics",
                    ImagePath = "/img/doctors/Paed/Dr. Gopalkrishna Shanbhag (Paed).png",
                    Specialization = "Pediatrician",
                    Experience = "20+ Years",
                    Languages = "English, Hindi, Kannada, Marathi",
                    Bio = "Expert in pediatric care with special interest in respiratory disorders.",
                    Interests = new List<string> { "Asthma Management", "Nutrition", "Infectious Diseases" }
                },
                new DoctorProfile
                {
                    Id = "rahul",
                    Name = "Dr. Rahul Malhotra",
                    Qualification = "MBBS, DCH",
                    Department = "Pediatrics",
                    ImagePath = "/img/doctors/Paed/Dr. Rahul Malhotra(Paed).png",
                    Specialization = "Pediatrician",
                    Experience = "15+ Years",
                    Languages = "English, Hindi, Kannada",
                    Bio = "Compassionate pediatrician focused on comprehensive child healthcare.",
                    Interests = new List<string> { "Newborn Care", "Growth Monitoring", "Preventive Pediatrics" }
                },

                // Unready Consultants & Patrons
                new DoctorProfile
                {
                    Id = "madan",
                    Name = "Dr. Madan Mohan Tavargeri",
                    Qualification = "Senior Consultant",
                    Department = "Patron",
                    ImagePath = "/img/doctors/Patrons/Dr. M N Tavargeri.png",
                    Specialization = "Senior Consultant",
                    Experience = "35+ Years",
                    Languages = "English, Hindi, Kannada, Marathi",
                    Bio = "Founding patron with decades of experience in medical practice.",
                    Interests = new List<string> { "Medical Education", "Healthcare Management", "Clinical Excellence" }
                },
                new DoctorProfile
                {
                    Id = "kumud",
                    Name = "Dr. Kumud Tavargeri",
                    Qualification = "Senior Consultant",
                    Department = "Patron",
                    ImagePath = "/img/doctors/Patrons/Dr. K M Tavargeri.png",
                    Specialization = "Senior Consultant",
                    Experience = "30+ Years",
                    Languages = "English, Hindi, Kannada, Marathi",
                    Bio = "Senior medical consultant and patron providing guidance and expertise.",
                    Interests = new List<string> { "Patient Care", "Medical Administration", "Quality Assurance" }
                },
                new DoctorProfile
                {
                    Id = "indumati",
                    Name = "Dr. Indumati Tavargeri",
                    Qualification = "Senior Consultant",
                    Department = "Patron",
                    ImagePath = "/img/doctors/Patrons/Dr. I V Tavargeri.jpg",
                    Specialization = "Senior Consultant",
                    Experience = "30+ Years",
                    Languages = "English, Hindi, Kannada, Marathi",
                    Bio = "Senior patron with extensive clinical and administrative experience.",
                    Interests = new List<string> { "Women's Healthcare", "Clinical Protocols", "Medical Ethics" }
                },
                new DoctorProfile
                {
                    Id = "sanjeev",
                    Name = "Dr. Sanjeev Kulkarni",
                    Qualification = "DGO, DNB",
                    Department = "Consultant",
                    ImagePath = "/img/doctors/Hon/Dr. Sanjeev Kulkarni (Hon.).png",
                    Specialization = "Consultant Gynaecologist",
                    Experience = "18+ Years",
                    Languages = "English, Hindi, Kannada",
                    Bio = "Honorary consultant providing expert gynaecological services.",
                    Interests = new List<string> { "Gynaecological Surgeries", "Infertility", "Menopause Management" }
                },
                new DoctorProfile
                {
                    Id = "ravindra",
                    Name = "Dr. Ravindra Joshi",
                    Qualification = "MBBS, DCH(BOM) MD, DNB(PAED)",
                    Department = "Pediatrics Consultant",
                    ImagePath = "/img/doctors/Hon/Dr. Ravindra Joshi (Paed).png",
                    Specialization = "Pediatrics Consultant",
                    Experience = "22+ Years",
                    Languages = "English, Hindi, Kannada, Marathi",
                    Bio = "Expert pediatric consultant with extensive clinical experience.",
                    Interests = new List<string> { "Neonatal Intensive Care", "Pediatric Emergencies", "Academic Medicine" }
                },

                // Duty Doctors
                new DoctorProfile
                {
                    Id = "minaz",
                    Name = "Dr. Minaz Peshmam",
                    Qualification = "Duty Doctor",
                    Department = "Duty Doctor",
                    ImagePath = "/img/doctors/Doctors-Gynae/Dr.Minaz (Duty Doctor).png",
                    Specialization = "General Medicine",
                    Experience = "5+ Years",
                    Languages = "English, Hindi, Kannada, Marathi",
                    Bio = "Duty doctor providing round-the-clock medical care and emergency services.",
                    Interests = new List<string> { "Emergency Medicine", "Primary Care", "Patient Triage" }
                },
                new DoctorProfile
                {
                    Id = "muskan",
                    Name = "Dr. Muskan",
                    Qualification = "Duty Doctor",
                    Department = "Duty Doctor",
                    ImagePath = "/img/doctors/Doctors-Gynae/Dr.Muskan (Duty Doctor).png",
                    Specialization = "General Medicine",
                    Experience = "4+ Years",
                    Languages = "English, Hindi, Kannada",
                    Bio = "Duty doctor specializing in initial assessment and emergency response.",
                    Interests = new List<string> { "Acute Care", "Diagnostic Medicine", "Healthcare Coordination" }
                },

                // Other Specialists
                new DoctorProfile
                {
                    Id = "akash",
                    Name = "Dr. Akash Grampurohit",
                    Qualification = "MBBS, MS (ENT), Fellowship in Rhinology",
                    Department = "ENT Specialist",
                    ImagePath = "/img/doctors/ENT/Dr. Akash Grapurohit(ENT).png",
                    Specialization = "ENT Surgeon & Rhinologist",
                    Experience = "8+ Years",
                    Languages = "English, Hindi, Kannada, Marathi",
                    Bio = "ENT specialist with fellowship training in rhinology and sinus surgery.",
                    Interests = new List<string> { "Sinus Surgery", "Nasal Disorders", "Voice Disorders" }
                },
                new DoctorProfile
                {
                    Id = "bhavna",
                    Name = "Dr. Bhavna Narang",
                    Qualification = "MBBS, DLO, DNB(ENT)",
                    Department = "ENT Specialist",
                    ImagePath = "/img/doctors/ENT/Dr.Bhavna Narang.png",
                    Specialization = "ENT Specialist",
                    Experience = "10+ Years",
                    Languages = "English, Hindi, Kannada",
                    Bio = "ENT specialist providing comprehensive ear, nose, and throat care.",
                    Interests = new List<string> { "Hearing Disorders", "Pediatric ENT", "Allergy Management" }
                }
            };
        }
    }
}