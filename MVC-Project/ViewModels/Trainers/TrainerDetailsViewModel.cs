namespace MVC_Project.ViewModels.Trainers
{
    public class TrainerDetailsViewModel : TrainerViewModel
    {
        public string DateOfBirth { get; set; } = default!;
        public string HireDate { get; set; } = default!;
        public int SessionsCount { get; set; }
    }
}
