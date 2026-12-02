using System.ComponentModel.DataAnnotations.Schema;

namespace Gym.Entities
{
    public class MemberShip : BaseEntity<int>
    {
        public int PlanId {  get; set; } // Fk
        public Plan plans {  get; set; }

        public int MemberId { get; set; } // Fk
        public Member Members { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        [NotMapped]
        public string Status => StartDate > DateTime.Now ? "UpComing"
                        : EndDate > DateTime.Now ? "Active"
                        : "Expired";
    }
}
