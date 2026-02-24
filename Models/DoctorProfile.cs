using System.Collections.Generic;

namespace TNH_Web.Models
{
    public class DoctorProfile
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Qualification { get; set; }
        public string Department { get; set; }
        public string ImagePath { get; set; }
        public string Specialization { get; set; }
        public string Experience { get; set; }
        public string Languages { get; set; }
        public string Bio { get; set; }
        public List<string> Interests { get; set; }
    }
}