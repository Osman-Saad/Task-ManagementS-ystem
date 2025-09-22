using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.PL.ViewModels
{
    public class ForgetPasswordViewModel
    {

        [EmailAddress]
        [Required]
        public string Email { get; set; }
    }
}
