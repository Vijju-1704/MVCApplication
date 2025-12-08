using System.ComponentModel.DataAnnotations;
using ValidationDemo.Enums;
using ValidationDemo.ValidationAttributes;

namespace ValidationDemo.Models
{
    public class EditUserModel
    {
        public EditUserModel()
        {
            DateOfBirth = DateTime.Today;
        }
        
        public int Id { get; set; }

        [Required(ErrorMessage = "Username is required")]
        [StringLength(10, MinimumLength = 3, ErrorMessage = "Username length must be within 3 to 10 characters")]
        [Display(Name = "User Name")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Email field must not be empty")]
        [CustomEmail(ErrorMessage = "Please enter a valid email address")]
        [Display(Name = "Email Address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Date of Birth is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Age field is mandatory")]
        [Range(18, 100, ErrorMessage = "Age must be between 18 and 100 years")]
        [Display(Name = "Age")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Please select your gender")]
        [Display(Name = "Gender")]
        public string Gender { get; set; }

        [Required(ErrorMessage = "Phone Number must be filled")]
        [Phone(ErrorMessage = "Invalid mobile number")]
        [Display(Name = "Mobile Number")]
        [IndianMobile(ErrorMessage = "Please enter a valid 10-digit Indian mobile number")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Please select a country")]
        [Display(Name = "Country")]
        public CountryEnum Country { get; set; }

        [Url(ErrorMessage = "Invalid Url")]
        [Display(Name = "Website (Optional)")]
        public string? Website { get; set; }

        [Display(Name = "Subscribe to Newsletter")]
        public bool SubscribeNewsletter { get; set; }

        // Password change fields (optional - leave blank to keep current password)
        [DataType(DataType.Password)]
        [Display(Name = "New Password (leave blank to keep current)")]
        [StringLength(12, MinimumLength = 6, ErrorMessage = "Password must be atleast 6 characters")]
        public string? NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Passwords must match")]
        [Display(Name = "Confirm New Password")]
        public string? ConfirmNewPassword { get; set; }
    }
}