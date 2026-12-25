namespace GymManagementSystemOnline.ViewModels.MemberViewModels
{
    public class MemberDetailsViewModel:MemberViewModel
    {
        public string DateOfBirth { get; set; } = default!;

        public string Address { get; set; } = default!;

        public string? PlanName { get; set; }

        public string? MembershipStartDate { get; set; }

        public string? MembershipEndDate { get; set; }

        public string? MembershipStatus { get; set; }
    }
}
