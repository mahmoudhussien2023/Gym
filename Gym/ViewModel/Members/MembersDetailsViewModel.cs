using Gym.ViewModel.Member;

namespace Gym.ViewModel.Members
{
    public class MembersDetailsViewModel : MemberViewModel
    {
        public string DateOfBirth { get; set; }
        public string Address { get; set; }

        // Current plan
        public String? PlanName { get; set; }
        public String? MemberShipStatus {  get; set; }

        public string? MembershipStartDate { get; set; }

        public string? MemberShipEndDate { get; set; }

    }
}
