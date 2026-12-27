using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace MVC_Project.ViewModels.Memberships
{
    public class CreateMembershipViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Choose a member")]
        [Display(Name = "Member")]
        public int MemberId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Choose a plan")]
        [Display(Name = "Plan")]
        public int PlanId { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Start date")]
        public DateTime? StartDate { get; set; }

        public IEnumerable<SelectListItem> Members { get; set; } = [];
        public IEnumerable<SelectListItem> Plans { get; set; } = [];
    }
}
