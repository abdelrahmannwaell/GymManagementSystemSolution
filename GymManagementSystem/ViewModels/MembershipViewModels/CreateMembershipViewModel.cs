using System.ComponentModel.DataAnnotations;

namespace GymManagementSystemOnline.ViewModels.MembershipViewModels
{
    public class CreateMembershipViewModel
    {
        [Range(1,9000,ErrorMessage ="Plan Must be a valid Range")]
        [Display(Name ="Plan")]
        public int PlanId { get; set; }
        [Range(1,9000,ErrorMessage ="Member must be in a valid Range")]
        [Display(Name ="Member")]

        public int MemberId { get; set; }
        [Required(ErrorMessage ="Start Date is required")]
        [Display(Name ="Start Date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }
    }
}
