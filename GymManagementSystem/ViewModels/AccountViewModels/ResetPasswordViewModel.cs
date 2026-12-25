using System.ComponentModel.DataAnnotations;

namespace GymManagementSystemOnline.ViewModels.AccountViewModels
{
    public class ResetPasswordViewModel
    {
        public string Email { get; set; } = default!;

        public string Token { get; set; } = default!;

        [Required(ErrorMessage ="New Password is Required")]
        [DataType(DataType.Password)]
        [Display(Name ="New Password")]
        public string NewPassword { get; set; } = default!;

        [Required(ErrorMessage = "Confirm Password is Required")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare(nameof(NewPassword),ErrorMessage ="Confirm Passowrd not match")]
        public string ConfirmPassword { get; set; } = default!;
    }
}
