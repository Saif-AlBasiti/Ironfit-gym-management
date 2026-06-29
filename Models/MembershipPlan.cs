using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Models
{
    public class MembershipPlan
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Plan Name")]
        public string PlanName { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        [Display(Name = "Price (JD)")]
        public decimal Price { get; set; }

        [Required]
        [Display(Name = "Duration (Months)")]
        public int DurationMonths { get; set; }

        public virtual ICollection<Subscription> Subscriptions { get; set; }
    }
}