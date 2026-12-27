namespace MVC_Project.ViewModels.Memberships
{
    public class MembershipViewModel
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public string MemberName { get; set; } = default!;
        public string PlanName { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = default!;

        //EndDate - DateTime.Now --> remaing time as a time span
        //Convert the remaing time into days
        //(int) --> convert the result into int
        //Max (0,..) --> membership expired --> replace negative numbers with 0
        public int RemainingDays => Math.Max(0, (int)Math.Ceiling((EndDate - DateTime.Now).TotalDays));
    }
}
