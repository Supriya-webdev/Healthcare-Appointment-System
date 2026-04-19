using System.ComponentModel.DataAnnotations;

namespace HealthCareSystem.Entities
{
    public class Patient
    {
        public int PatientId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Range(1, 120)]
        public int Age { get; set; }

        [Required]
        public string Gender { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^\d{10}$")]
        public string PhoneNumber { get; set; } = string.Empty;

        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string MedicalNotes { get; set; } = string.Empty;
    }
}