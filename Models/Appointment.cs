using System;
using System.ComponentModel.DataAnnotations;

namespace SalaFitness.Models
{
    public class Appointment
    {
        public int AppointmentId { get; set; }

        [Required(ErrorMessage = "Member is required")]
        public int MemberId { get; set; }

        [Required(ErrorMessage = "Trainer is required")]
        public int TrainerId { get; set; }

        [Required(ErrorMessage = "Date and time are required")]
        public DateTime AppointmentDate { get; set; }

        [StringLength(500)]
        public string Notes { get; set; }

        public Member Member { get; set; }
        public Trainer Trainer { get; set; }
    }
}
