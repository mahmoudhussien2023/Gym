using System.ComponentModel.DataAnnotations;

namespace Gym.ViewModel.Plan
{
    public class EditPlanViewModel
    {
        [Display (Name="Plan")]
        public string PlanName { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(200 , MinimumLength = 5 , ErrorMessage ="Description length between 5 And 200")]
        public string Description { get; set; }

        [Required(ErrorMessage ="Duration is Required")]
        [Range(1,365,ErrorMessage ="Duration must be between 1 And 365")]
        [Display (Name = "Duration (Days)")]
        public int DurationDays { get; set; }

        [Required(ErrorMessage ="Price is Required")]
        [Range (0.01,10000, ErrorMessage ="Price is must be greater than 0 ")]
        public decimal Price { get; set; }
      
    }
}
