using System;
using System.ComponentModel.DataAnnotations;

namespace UserOnboardingApi.Models
{
    public enum UserStatus
    {
        Pending,
        Approved,
        Rejected
    }

    public class User
    {
        public Guid Id { get; set; }
        [Required]
        public required string Username { get; set; }
        [Required]
        public required string Email { get; set; }
        [Required]
        public required string PasswordHash { get; set; }
        public UserStatus Status { get; set; } = UserStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ApprovedAt { get; set; }
        public DateTime? RejectedAt { get; set; }
        public bool IsAdmin { get; set; } = false;
    }
}