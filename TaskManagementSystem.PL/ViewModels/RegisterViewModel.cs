using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.PL.ViewModels
{
    public class RegisterViewModel
    {
        [MaxLength(100)]
        [Display(Name ="First Name")]
        public string FirstName { get; set; }
        [MaxLength(100)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }
        [Display(Name = "Email")]
        [EmailAddress]
        public string Email { get; set; }
        [DataType(DataType.Password)]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters.")]
        public string Password { get; set; }
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Password and Confirm Password do not match.")]
        public string ComfirmPassword { get; set; }
        public bool AgreeTerms { get; set; }
    }
}
