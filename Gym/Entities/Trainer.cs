using Gym.Entities.Enums;

namespace Gym.Entities
{
    public class Trainer : GymUser
    {
        // CreateAt
        public Specialicty specialicty { get; set; }

        public ICollection<session> Sessions { get; set; }
    }
}
