using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace YourNamespace.Controllers
{
    public class DoctorDetailsController : Controller
    {
        // Dictionary to store doctor details
        private static readonly Dictionary<string, Doctor> Doctors = new()
        {
            {
                "sudhindra", new Doctor
                {
                    Id = "sudhindra",
                    Name = "Dr. Sudhindra T Kalkeri",
                    Image = "/img/doctors/Anesthesia/Dr. Sudhindra T Kalkeri (Anesth).JPG",
                    Department = "Anesthesia",
                    Qualification = "MD, DA - Anaesthesiologist",
                    Designation = "Consultant Anaesthesiologist",
                    Specialization = "General Anesthesia, Regional Anesthesia, Pain Management",
                    Experience = "Over 15 years of experience in anesthesia",
                    Education = "MD in Anesthesia, DA (Diploma in Anesthesia)",
                    Achievements = new List<string>
                    {
                        "Gold Medalist in MD",
                        "Published 10+ research papers",
                        "Member of Indian Society of Anesthesiologists"
                    },
                    Languages = "English, Hindi, Kannada, Marathi",
                    Biography = "Dr. Sudhindra Kalkeri is a highly experienced anaesthesiologist with expertise in various anesthesia techniques..."
                }
            },
            {
                "omkar", new Doctor
                {
                    Id = "omkar",
                    Name = "Dr. Omkar Patil",
                    Image = "/img/doctors/Dr-Omkar-Patil.JPG",
                    Department = "Anesthesia & Critical Care",
                    Qualification = "MBBS, MD, DNB, Anesthesiology",
                    Designation = "Consultant - Anesthesia & Critical Care",
                    Specialization = "Critical Care, ICU Management, Pain Medicine",
                    Experience = "12+ years in anesthesia and critical care",
                    Education = "MBBS, MD (Anesthesiology), DNB",
                    Achievements = new List<string>
                    {
                        "Fellowship in Critical Care",
                        "Expert in ventilator management",
                        "Training in advanced life support"
                    },
                    Languages = "English, Hindi, Marathi",
                    Biography = "Dr. Omkar Patil specializes in critical care and anesthesia management..."
                }
            },
            // Add all other doctors similarly
            {
                "bharati", new Doctor
                {
                    Id = "bharati",
                    Name = "Dr. Bharati Korlhalli",
                    Image = "/img/doctors/Doctors-Gynae/Dr. Bharati Korlhalli..JPG",
                    Department = "OBG/Gynae",
                    Qualification = "DGO, DHA",
                    Designation = "Director & Consulting Gynaecologist",
                    Specialization = "High-Risk Pregnancy, Infertility, Gynecological Surgeries",
                    Experience = "Over 25 years of extensive experience",
                    Education = "DGO, DHA (Diploma in Hospital Administration)",
                    Achievements = new List<string>
                    {
                        "Performed 5000+ successful deliveries",
                        "Expert in laparoscopic surgeries",
                        "Pioneer in infertility treatments"
                    },
                    Languages = "English, Hindi, Kannada, Marathi",
                    Biography = "Dr. Bharati Korlhalli is the Director of TNH Hospital with vast experience..."
                }
            }
            // Add all other doctors...
        };

        [Route("doctors/{id}")]
        public IActionResult Index(string id)
        {
            if (Doctors.TryGetValue(id.ToLower(), out var doctor))
            {
                return View(doctor);
            }
            
            // Return 404 if doctor not found
            return NotFound();
        }
    }

    public class Doctor
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public string Department { get; set; }
        public string Qualification { get; set; }
        public string Designation { get; set; }
        public string Specialization { get; set; }
        public string Experience { get; set; }
        public string Education { get; set; }
        public List<string> Achievements { get; set; }
        public string Languages { get; set; }
        public string Biography { get; set; }
    }
}