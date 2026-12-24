using MVC_Project.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace MVC_Project.ViewModels.Trainers
{
    public class UpdateTrainerViewModel
    {
        // Name is displayed as read-only in the edit form.
        public string? Name { get; set; }

        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; } = default!;

        [Required]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Enter a valid Egyptian phone number")]
        public string Phone { get; set; } = default!;

        [Required]
        [EnumDataType(typeof(Specialties))]
        public Specialties Specialty { get; set; }

        [Required]
        [Range(1, 9000)]
        [Display(Name = "Building No.")]
        public int BuildingNumber { get; set; }

        [Required]
        [StringLength(150, MinimumLength = 2)]
        [RegularExpression(@"^[a-zA-Z\s]+$")]
        public string City { get; set; } = default!;

        [Required]
        [StringLength(150, MinimumLength = 2)]
        [RegularExpression(@"^[a-zA-Z\s]+$")]
        public string Street { get; set; } = default!;
    }
}
