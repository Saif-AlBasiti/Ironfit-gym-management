using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Models
{
    public class Member
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Display(Name = "Phone Number")]
        public string Phone { get; set; }

        public string Gender { get; set; }

        [Display(Name = "Date of Birth")]
        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        [Display(Name = "Join Date")]
        public DateTime JoinDate { get; set; }

        public string UserId { get; set; }

        public int? TrainerId { get; set; }
        public virtual Trainer Trainer { get; set; }

        public virtual ICollection<Subscription> Subscriptions { get; set; }
    }
}