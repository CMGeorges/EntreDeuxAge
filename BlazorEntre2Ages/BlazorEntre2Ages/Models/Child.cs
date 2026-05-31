using System;

namespace BlazorEntre2Ages.Models
{
    public class Child
    {
        public Guid Id { get; set; }
        public Guid ParentId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Allergies { get; set; }
        public string SpecialNeeds { get; set; }
        public string MedicalNotes { get; set; }
        public string EmergencyContactName { get; set; }
        public string EmergencyContactPhone { get; set; }
        public string DoctorName { get; set; }
        public string DoctorPhone { get; set; }
        public string HealthCardNumber { get; set; }

        public int AgeInMonths => (int)((DateTime.Today - DateOfBirth).TotalDays / 30.44);
        public string AgeDisplay => AgeInMonths < 24
            ? $"{AgeInMonths} mois"
            : $"{AgeInMonths / 12} an{(AgeInMonths / 12 > 1 ? "s" : "")}";
    }
}
