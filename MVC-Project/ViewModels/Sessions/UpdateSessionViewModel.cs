using System.ComponentModel.DataAnnotations;

namespace MVC_Project.ViewModels.Sessions
{
    public class UpdateSessionViewModel
    {
        [Required(ErrorMessage = "Description is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Description must be between 2 and 100 characters")]
        public string Description { get; set; } = default!;

        [Range(1, int.MaxValue, ErrorMessage = "Choose a trainer")]
        [Display(Name = "Trainer")]
        public int TrainerId { get; set; }

        [Required]
        [Display(Name = "Start date & time")]
        public DateTime StartDate { get; set; }

        [Required]
        [Display(Name = "End date & time")]
        public DateTime EndDate { get; set; }
    }
}
