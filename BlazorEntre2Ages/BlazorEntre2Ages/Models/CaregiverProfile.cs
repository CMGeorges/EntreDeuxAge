using System;

namespace BlazorEntre2Ages.Models
{
    public enum VerificationStatus { Pending = 0, InReview = 1, Approved = 2, Rejected = 3 }
    public enum ServiceType { HomeCare = 0, TransportToSchool = 1, BridgeCare = 2, NightCare = 3, FullDay = 4 }

    public class CaregiverProfile
    {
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
        public string OfferedServices { get; set; }
        public string Availability { get; set; }
        public string Bio { get; set; }
        public string Languages { get; set; }
        public double Rating { get; set; }
        public int ReviewCount { get; set; }
        public bool HasVehicle { get; set; }
        public string CoverageArea { get; set; }
        public string ProfilePhotoUrl { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigational — populated from UserService
        public string CaregiverName { get; set; }
        public string CaregiverCity { get; set; }

        public string StatusBadge => BackgroundCheckStatus switch
        {
            VerificationStatus.Approved => "Vérifié",
            VerificationStatus.InReview => "En révision",
            VerificationStatus.Rejected => "Refusé",
            _ => "En attente"
        };
    }
}
