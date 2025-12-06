using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using ValidationDemo.ValidationAttributes;

namespace ValidationDemo.Models
{
    public class UserRegistrationModel
    {
        [Required(ErrorMessage ="Username is required")]
        [StringLength(10,MinimumLength =3,ErrorMessage ="Username length must be within 3 to 10 characters")]
        [Display(Name ="User Name")]
        [Alphanumeric(ErrorMessage = "Username can only contain letters and numbers")] 
        public string Username { get; set; }

        [Required(ErrorMessage ="Email field must not be empty")]
        [CustomEmail(ErrorMessage = "Please enter a valid email address")]
        [Display(Name="Email Address")]
        public string Email { get; set; }

        [Required(ErrorMessage ="Password is required")]
        [StringLength(12,MinimumLength =6,ErrorMessage ="Password must be atleast 6 characters")]
        [DataType(DataType.Password)]
        [Display(Name ="Password")]
        public string Password { get; set; }

        [Required(ErrorMessage ="Confirm Password field is required")]
        [DataType(DataType.Password)]
        [Compare("Password",ErrorMessage ="Confirm Password and Password must be same")]
        [Display(Name="Confirm Password")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage ="Age field is mandatory")]
        [Range(18,100,ErrorMessage ="Age must be between 18 and 100 years")]
        [Display(Name ="Age")]
        public int  Age { get; set; }

        [Required(ErrorMessage ="Phone Number must be filled")]
        [Phone(ErrorMessage ="Invalid mobile number")]
        [Display(Name ="Mobile Number")]
        [IndianMobile(ErrorMessage = "Please enter a valid 10-digit Indian mobile number")]
        public string PhoneNumber { get; set; }

        [Url(ErrorMessage ="Invalid Url")]
        [Display(Name ="Website(Optional)")]
        public string? Website { get; set; }
        public bool IsActive { get; set; } = true;  // Default is active
        public DateTime? DeletedAt { get; set; }

        //[Required(ErrorMessage ="Please accept the terms")]
        //[Range(typeof(bool),"true","false",ErrorMessage ="You must accept the terms and conditions")]
        //[Display(Name ="Accept Terms")]
        //public bool AcceptTerms { get; set; }
    }
}
