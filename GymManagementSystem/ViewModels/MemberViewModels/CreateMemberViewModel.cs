using GymManagementSystemOnline.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystemOnline.ViewModels.MemberViewModels
{
    public class CreateMemberViewModel
    {
        [Required(ErrorMessage ="Profile Photo is Required")]
        [Display(Name="Profile Photo")]
        public IFormFile PhotoFile { get; set; } = default!;

        [Required(ErrorMessage ="Name is Required")]
        [StringLength(50,MinimumLength =2,ErrorMessage ="Name must be between 2 and 50")]
        [RegularExpression(@"^[a-zA-Z\s]+$",ErrorMessage ="Name must be letters or spaces only")]
        public string Name { get; set; } = default!;


        [Required(ErrorMessage ="Email is Required")]
        [StringLength(100,ErrorMessage ="Email at max is 100 Chars")]
        [EmailAddress(ErrorMessage ="Wrong Email Format")]
        public string Email { get; set; } = default!;



        [Required(ErrorMessage ="Phone is Required")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^(010|011|012|015)\d{8}$",ErrorMessage ="Phone must be Egyptian Number")]
        public string Phone { get; set; } = default!;


        [Required(ErrorMessage ="Date Of Birth is Required")]
        [DataType(DataType.Date)]
        [Display(Name ="Date Of Birth")]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage ="Gender is Required")]
        [EnumDataType(typeof(Gender))]
        public Gender  Gender { get; set; }

        [Required(ErrorMessage ="Building Number is Required")]
        [Range(1,9000,ErrorMessage ="Building Number Must be in valid Range[1-9000]")]
        [Display(Name="Building No.")]

        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "City is Required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "City must be between 2 and 50")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City must be letters or spaces only")]
        public string City { get; set; } = default!;

        [Required(ErrorMessage = "Street is Required")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 200")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Streets must be letters or spaces only")]
        public string Street { get; set; } = default!;
    }
}
