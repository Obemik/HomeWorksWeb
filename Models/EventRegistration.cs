using System.ComponentModel.DataAnnotations;

namespace EventRegistrationApp.Models
{
    public enum TicketType
    {
        Standard,
        VIP,
        Student
    }

    public enum ParticipationType
    {
        Online,
        Offline
    }

    public class EventRegistration
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PhoneNumber { get; set; }

        [Required]
        [Range(1, 120)]
        public int Age { get; set; }

        [Required]
        [Range(1, 100)]
        public int TicketCount { get; set; }

        [Required]
        public TicketType TicketType { get; set; }

        [Required]
        public ParticipationType ParticipationType { get; set; }

        public bool IncludeLunch { get; set; }

        public bool NeedsCertificate { get; set; }

        public string Comment { get; set; }
    }
}