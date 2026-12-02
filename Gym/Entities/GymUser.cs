using Gym.Entities.Enums;

namespace Gym.Entities
{
    public class GymUser : BaseEntity<int>
    {
            
        public int Id { get; set; }
        public string Name { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public DateTime DateOfBirth { get; set; }

        public Gunder gunder { get; set; }

        public Address adress { get; set; }
    }
}
