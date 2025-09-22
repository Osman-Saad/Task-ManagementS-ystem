using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.PL.ViewModels
{
    public class ReseatPasswordViewModel
    {
        [Display(Name ="New Password")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters.")]
        public string NewPassword { get; set; }
        [Display(Name = "Comfirm Password")]
        [Compare("NewPassword", ErrorMessage = "New Password and Confirm Password do not match.")]
        public string ComfirmPassword { get; set; }
    }
}
