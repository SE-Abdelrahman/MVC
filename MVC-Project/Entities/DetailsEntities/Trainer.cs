using MVC_Project.Entities.Enums;

namespace MVC_Project.Entities.DetailsEntities
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialties Specialties { get; set; }
        public ICollection<Session> Sessions { get; set; } = new List<Session>();
    }
}
