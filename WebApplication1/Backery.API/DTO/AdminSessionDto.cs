using System.ComponentModel.DataAnnotations;
using WebApplication2.Properties.Models;

namespace WebApplication2.Properties.DTOs
{
    // DTO for reading AdminSession data
    public class AdminSessionReadDto
    {
        public int SessionId { get; set; }
        public string AdminId { get; set; }
        public string SessionToken { get; set; }
        public string IpAddress { get; set; }
        public string UserAgent { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsActive { get; set; }
        public DateTime? LoggedOutAt { get; set; }

        // Navigation property data
        public string AdminUsername { get; set; }
        public string AdminEmail { get; set; }
    }

    // DTO for creating new AdminSession (used internally when an admin logs in)
    public class CreateAdminSessionDto
    {
        [Required]
        public string AdminId { get; set; }

        [Required]
        [MaxLength(255)]
        public string SessionToken { get; set; }

        [MaxLength(45)]
        public string IpAddress { get; set; }

        [MaxLength(500)]
        public string UserAgent { get; set; }

        [Required]
        public DateTime ExpiresAt { get; set; }

        public bool IsActive { get; set; } = true;
    }

    // Mapper class for converting between models and DTOs
    public static class AdminSessionMapper
    {
        public static AdminSessionReadDto ToDto(AdminSession session)
        {
            return new AdminSessionReadDto
            {
                SessionId = session.SessionId,
                AdminId = session.AdminId,
                SessionToken = session.SessionToken,
                IpAddress = session.IpAddress,
                UserAgent = session.UserAgent,
                CreatedAt = session.CreatedAt,
                ExpiresAt = session.ExpiresAt,
                IsActive = session.IsActive,
                LoggedOutAt = session.LoggedOutAt,
                AdminUsername = session.Admin?.UserName,
                AdminEmail = session.Admin?.Email
            };
        }

        public static AdminSessionListDto ToListDto(AdminSession session)
        {
            return new AdminSessionListDto
            {
                SessionId = session.SessionId,
                AdminId = session.AdminId,
                IpAddress = session.IpAddress,
                CreatedAt = session.CreatedAt,
                LoggedOutAt = session.LoggedOutAt,
                IsActive = session.IsActive,
                AdminUsername = session.Admin?.UserName,
                AdminEmail = session.Admin?.Email
            };
        }

        public static AdminSession ToModel(CreateAdminSessionDto dto)
        {
            return new AdminSession
            {
                AdminId = dto.AdminId,
                SessionToken = dto.SessionToken,
                IpAddress = dto.IpAddress,
                UserAgent = dto.UserAgent,
                CreatedAt = DateTime.Now,
                ExpiresAt = dto.ExpiresAt,
                IsActive = dto.IsActive
            };
        }

        public static List<AdminSessionReadDto> ToDtoList(List<AdminSession> sessions)
        {
            return sessions.Select(ToDto).ToList();
        }

        public static List<AdminSessionListDto> ToListDtoList(List<AdminSession> sessions)
        {
            return sessions.Select(ToListDto).ToList();
        }
    }

    public class AdminSessionListDto
    {
        public int SessionId { get; set; }
        public string AdminId { get; set; }
        public string IpAddress { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LoggedOutAt { get; set; }
        public bool IsActive { get; set; }

        public string AdminUsername { get; set; }
        public string AdminEmail { get; set; }
    }
}
