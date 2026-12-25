using System.ComponentModel.DataAnnotations;

namespace GymManagementSystemOnline.ViewModels.PlanViewModels
{
    public class UpdatePlanViewModel
    {

        [Display(Name ="Plan")]
        public string PlanName { get; set; } = default!;


        [Required(ErrorMessage ="Description is Required")]
        [StringLength(200,MinimumLength =5,ErrorMessage ="Description Must Be between 5 and 200")]
        public string Description { get; set; } = default!;


        [Required(ErrorMessage ="Price is Required")]
        [Range(0.1,10000,ErrorMessage ="Price Must be between 0.1 and 10000")]
        [Display(Name ="Price [EGP]")]

        public decimal Price { get; set; }

        [Required(ErrorMessage ="Duration Days is Required")]
        [Range(1,365,ErrorMessage ="Duration must be between 1 and 365")]
        [Display(Name ="Duration [In Days]")]
        public int DurationDays { get; set; }
    }
}
