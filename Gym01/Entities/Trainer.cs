using Gym01.Entities.Enums;

namespace Gym01.Entities
{
    public class Trainer : GymUser
    {
        public Specialties Speciality { get; set; }

        public ICollection<Session> Sessions { get; set; } = default!;
    }
}
