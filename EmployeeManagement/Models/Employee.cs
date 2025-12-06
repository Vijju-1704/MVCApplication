using System.ComponentModel.DataAnnotations;

public class Employee
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, MinimumLength = 2)]
    [Display(Name = "Full Name")]
    public string Name { get; set; }

    [Required]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    [Display(Name = "Email Address")]
    public string Email { get; set; }

    [Required]
    [Phone]
    [Display(Name = "Phone Number")]
    public string Phone { get; set; }

    [Required]
    [Range(18, 65, ErrorMessage = "Age must be between 18 and 65")]
    public int Age { get; set; }

    [Required]
    [Display(Name = "Department")]
    public string Department { get; set; }

    [Required]
    [Range(1000, 100000)]
    [DataType(DataType.Currency)]
    [Display(Name = "Monthly Salary")]
    public decimal Salary { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Join Date")]
    public DateTime JoinDate { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; }
}