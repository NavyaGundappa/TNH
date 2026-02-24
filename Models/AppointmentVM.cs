using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace TNH_Web.Models
{
    public class AppointmentVM
    {
        [Required(ErrorMessage = "Please enter your first name")]
        [MaxLength(100, ErrorMessage = "Please enter less than 50 characters ")]
        [MinLength(5, ErrorMessage = "Please minimum 5 characters")]
        [DataType(DataType.Text)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please enter email address")]
        [StringLength(maximumLength: 100,
        ErrorMessage = "Email address accept maximum {0} characters")]
        [EmailAddress]
        [RegularExpression("^[a-zA-Z0-9_\\.-]+@([a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,6}$", ErrorMessage = "Enter a valid email id")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please enter 10 digit mobile number")]
        [MaxLength(10, ErrorMessage = "Please enter 10 digit mobile number")]
        [MinLength(10, ErrorMessage = "Please enter 10 digit mobile number")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "Please enter valid mobile number")]
        public string Phone { get; set; }
        public string AppDate { get; set; }
        public string AppTime { get; set; }

        [Required(ErrorMessage = "Please enter your message")]
        public string Message { get; set; }

        [Required(ErrorMessage = "Please enter captcha code")]
        public string StrCaptcha { get; set; }
    }
}