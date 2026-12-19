namespace Gym.Entities
{
    public class Member : GymUser
    {
    // create At

        public string? Photo {  get; set; }

        public ICollection<MemberShip> plans { get; set; }
    }
}
