using System.ComponentModel.DataAnnotations;

namespace UserOnboardingApi.DTOs
{
    public class RegisterRequest
    {
        [Required]
    public required string Username { get; set; }
        [Required]
        [EmailAddress]
    public required string Email { get; set; }
        [Required]
    public required string Password { get; set; }
    }

    public class LoginRequest
    {
        [Required]
    public required string Username { get; set; }
        [Required]
    public required string Password { get; set; }
    }
}