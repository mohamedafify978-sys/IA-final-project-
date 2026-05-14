using Microsoft.IdentityModel.Tokens;
using Eventra.Data.Interface;
using Eventra.DTOs;
using Eventra.DTOs.Auth;
using Eventra.Models;
using Eventra.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Eventra.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _users;
        private readonly IGenericRepository<Organizer> _organizers;
        private readonly IGenericRepository<Participant> _participants;
        private readonly IConfiguration _config;
        private readonly INotificationService _notif;

        public AuthService(
            IUserRepository users,
            IGenericRepository<Organizer> organizers,
            IGenericRepository<Participant> participants,
            IConfiguration config,
            INotificationService notif)
        {
            _users        = users;
            _organizers   = organizers;
            _participants = participants;
            _config       = config;
            _notif        = notif;
        }

        public async Task<ServiceResult<AuthResponseDto>> RegisterAsync(RegisterDto dto)
        {
            if (await _users.EmailExistsAsync(dto.Email.ToLower()))
                return ServiceResult<AuthResponseDto>.Fail("Email already registered.");

            if (!Enum.TryParse<UserRole>(dto.Role, true, out var role) || role == UserRole.Admin)
                return ServiceResult<AuthResponseDto>.Fail("Role must be 'Organizer' or 'Participant'.");

            if (role == UserRole.Organizer && string.IsNullOrWhiteSpace(dto.OrganizationName))
                return ServiceResult<AuthResponseDto>.Fail("OrganizationName is required for Organizers.");

            var user = new User
            {
                Email        = dto.Email.ToLower(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                FirstName    = dto.FirstName,
                LastName     = dto.LastName,
                PhoneNumber  = dto.PhoneNumber,
                Role         = role,
            };
            await _users.AddAsync(user);

            if (role == UserRole.Organizer)
                await _organizers.AddAsync(new Organizer
                {
                    UserId           = user.UserId,
                    OrganizationName = dto.OrganizationName!,
                    Bio              = dto.Bio,
                    WebsiteUrl       = dto.WebsiteUrl,
                });
            else
                await _participants.AddAsync(new Participant { UserId = user.UserId });

            await _notif.SendNotificationAsync(
                user.UserId,
                "Welcome to Eventra!",
                "We are glad to have you here. Start exploring events now!",
                NotificationType.Information
            );

            return ServiceResult<AuthResponseDto>.Ok(new AuthResponseDto
            {
                Token    = GenerateToken(user),
                UserId   = user.UserId.ToString(),
                Email    = user.Email,
                FullName = $"{user.FirstName} {user.LastName}",
                Role     = role.ToString(),
            });
        }

        public async Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginDto dto)
        {
            var user = await _users.FindByEmailAsync(dto.Email.ToLower());
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return ServiceResult<AuthResponseDto>.Fail("Invalid email or password.");

            if (!user.IsActive)   return ServiceResult<AuthResponseDto>.Fail("Account is inactive.");
            if (user.IsBlocked)   return ServiceResult<AuthResponseDto>.Fail($"Account is blocked. Reason: {user.BlockedReason}");

            if (user.Role == UserRole.Organizer)
            {
                var org = await _organizers.GetByIdAsync(user.UserId);
                if (org == null || !org.IsApproved)
                    return ServiceResult<AuthResponseDto>.Fail("Your organizer account is pending approval by an admin.");
            }

            return ServiceResult<AuthResponseDto>.Ok(new AuthResponseDto
            {
                Token    = GenerateToken(user),
                UserId   = user.UserId.ToString(),
                Email    = user.Email,
                FullName = $"{user.FirstName} {user.LastName}",
                Role     = user.Role.ToString(),
            });
        }

        private string GenerateToken(User user)
        {
            var key   = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Email,          user.Email),
                new Claim(ClaimTypes.Role,           user.Role.ToString()),
                new Claim("FullName",                $"{user.FirstName} {user.LastName}"),
            };
            var token = new JwtSecurityToken(
                issuer:            _config["Jwt:Issuer"],
                audience:          _config["Jwt:Audience"],
                claims:            claims,
                expires:           DateTime.UtcNow.AddDays(7),
                signingCredentials: creds);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
