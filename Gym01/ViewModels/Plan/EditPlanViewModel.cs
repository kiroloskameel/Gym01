using System.ComponentModel.DataAnnotations;

namespace Gym01.ViewModels.Plan
{
    public class EditPlanViewModel
    {
        public string Name { get; set; }

        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }
        [Range(1, 365)]
        public int DurationDays { get; set; }
        [Required(ErrorMessage = "Description is Requried")]
        public string Description { get; set; }
    }
}