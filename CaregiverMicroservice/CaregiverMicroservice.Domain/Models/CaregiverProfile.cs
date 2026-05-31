using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CaregiverMicroservice.Domain.Models
{
    public class CaregiverProfile
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public VerificationStatus BackgroundCheckStatus { get; set; } = VerificationStatus.Pending;
        public DateTime? BackgroundCheckDate { get; set; }
        public bool RcpCertified { get; set; }
        public DateTime? RcpExpiryDate { get; set; }
        public bool FirstAidCertified { get; set; }
        public DateTime? FirstAidExpiryDate { get; set; }
        public bool ChildcareCertified { get; set; }
        public decimal HourlyRate { get; set; }
        public string OfferedServices { get; set; } // comma-separated ServiceType values
        public string Availability { get; set; } // JSON schedule: days and hours available
        public string Bio { get; set; }
        public string Languages { get; set; }
        public double Rating { get; set; }
        public int ReviewCount { get; set; }
        public bool HasVehicle { get; set; }
        public string CoverageArea { get; set; } // cities/postal codes covered
        public string ProfilePhotoUrl { get; set; }
        public bool IsActive { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
