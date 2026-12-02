using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.PlanVMs
{
    public class UpdatePlanViewModel
    {
        [Display(Name ="Plan")]
        public string PlanName { get; set; }

        [Required(ErrorMessage = "Description is Required")]
        [Length(5, 200, ErrorMessage = "Description must be between 5 and 200")]
        public string Description { get; set; }

        [Display(Name ="Price [EGP]")]
        [Required(ErrorMessage = "Price is Required")]
        [Range(0.1, 10000, ErrorMessage = "Price is between 0.1 - 10000")]
        public decimal Price { get; set; }

        [Display(Name ="Duration [In Days]")]
        [Required(ErrorMessage = "Duartion Days is Required")]
        [Range(1, 365, ErrorMessage = "Duration days must be between 1-365")]
        public int DurationDays { get; set; }
    }
}
