using System.ComponentModel.DataAnnotations;

namespace GymManagementSystemOnline.ViewModels.AccountViewModels
{
    public class ForgetPasswordViewModel
    {
        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress(ErrorMessage = "Must be a valid Email")]
        public string Email { get; set; } = default!;
    }
}
