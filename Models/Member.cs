using System.ComponentModel.DataAnnotations;

namespace SalaFitness.Models
{
    public class Member
    {
        public int MemberId { get; set; }

        [Required(ErrorMessage = "First name is required")]
        [StringLength(50)]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(50)]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Subscription is required")]
        public int SubscriptionId { get; set; }

        public Subscription Subscription { get; set; }
    }
}
