using System;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Models
{
    public class Subscription
    {
        public int Id { get; set; }

        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }

        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; }

        [Display(Name = "Amount Paid")]
        public decimal AmountPaid { get; set; }

        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; }

        [Display(Name = "Transaction ID")]
        public string TransactionId { get; set; }

        public int MemberId { get; set; }
        public virtual Member Member { get; set; }

        public int MembershipPlanId { get; set; }
        public virtual MembershipPlan MembershipPlan { get; set; }
    }
}