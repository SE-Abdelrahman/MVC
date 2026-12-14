namespace MVC_Project.Entities.DetailsEntities
{
    public class Member : GymUser
    {
        public string? Photo { get; set; }
        public DateTime JoinDate { get; set; }
        public ICollection<Membership> MemberSubscriptions { get; set; } = new List<Membership>();
    }
}
