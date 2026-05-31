using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChildMicroservice.Domain.Models
{
    public class Child
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }
        public Guid ParentId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Allergies { get; set; }
        public string SpecialNeeds { get; set; }
        public string MedicalNotes { get; set; }
        public string EmergencyContactName { get; set; }
        [Phone] public string EmergencyContactPhone { get; set; }
        public string DoctorName { get; set; }
        [Phone] public string DoctorPhone { get; set; }
        public string HealthCardNumber { get; set; }
    }
}
