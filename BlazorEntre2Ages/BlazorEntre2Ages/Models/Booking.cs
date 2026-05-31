using System;

namespace BlazorEntre2Ages.Models
{
    public enum BookingStatus { Pending = 0, Confirmed = 1, InProgress = 2, Completed = 3, Cancelled = 4 }
    public enum BookingServiceType { HomeCare = 0, TransportToSchool = 1, BridgeCare = 2, NightCare = 3, FullDay = 4 }

    public class Booking
    {
        public Guid Id { get; set; }
        public Guid ParentId { get; set; }
        public Guid CaregiverId { get; set; }
        public Guid ChildId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public BookingServiceType ServiceType { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Pending;
        public string PickupAddress { get; set; }
        public string DropoffAddress { get; set; }
        public string ParentNotes { get; set; }
        public string CaregiverNotes { get; set; }
        public decimal TotalAmount { get; set; }
        public bool IsEmergencyBooking { get; set; }
        public DateTime CreatedAt { get; set; }

        public string ServiceTypeLabel => ServiceType switch
        {
            BookingServiceType.HomeCare => "Garde à domicile",
            BookingServiceType.TransportToSchool => "Transport à la garderie",
            BookingServiceType.BridgeCare => "Garde pont (avant garderie)",
            BookingServiceType.NightCare => "Garde de nuit",
            BookingServiceType.FullDay => "Journée complète",
            _ => "Inconnu"
        };

        public string StatusLabel => Status switch
        {
            BookingStatus.Pending => "En attente",
            BookingStatus.Confirmed => "Confirmé",
            BookingStatus.InProgress => "En cours",
            BookingStatus.Completed => "Terminé",
            BookingStatus.Cancelled => "Annulé",
            _ => "Inconnu"
        };
    }
}
