using Eventra.Models;

namespace Eventra.DTOs.Auth
{
    public class RegisterDto
    {
        // Core fields (Must be sent by React)
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        // The field React currently uses
        public string? FullName { get; set; }

        // Your old fields (Made Nullable so they don't cause 400 errors)
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }

        // Organizer specific (Optional)
        public string? OrganizationName { get; set; }
        public string? Bio { get; set; }
        public string? WebsiteUrl { get; set; }
    }
}