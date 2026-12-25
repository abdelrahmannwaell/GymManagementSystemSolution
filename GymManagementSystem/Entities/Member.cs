using GymManagementSystemOnline.Entities.Enums;

namespace GymManagementSystemOnline.Entities
{
    public class Member:GymUser
    {
      

        public string? Photo { get; set; }

        public ICollection<Membership> MemberSubscriptions { get; set; } = default!;
    }
}
