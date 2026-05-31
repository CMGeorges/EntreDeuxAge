using System;

namespace BlazorEntre2Ages.Models
{
    public enum UserRole { Parent = 0, Caregiver = 1, Admin = 2 }

    public class User
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string ZipCode { get; set; }
        public string Phone { get; set; }
        public string Phone2 { get; set; }
        public UserRole Role { get; set; } = UserRole.Parent;
        public DateTime? DateOfBirth { get; set; }
        public string ProfilePhotoUrl { get; set; }
        public bool IsVerified { get; set; }
        public DateTime CreatedAt { get; set; }

        public string ConfirmPassword { get; set; }
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
    }
}