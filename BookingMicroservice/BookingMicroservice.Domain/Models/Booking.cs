using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookingMicroservice.Domain.Models
{
    public class Booking
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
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
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
