using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Properties.DTOs
{
    public class PermissionDto
    {
        public int PermissionId { get; set; }
        public string Resource { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    public class CreatePermissionDto
    {
        [Required(ErrorMessage = "Resource is required")]
        [MaxLength(100)]
        public string Resource { get; set; } = string.Empty;

        [Required(ErrorMessage = "Action is required")]
        [MaxLength(50)]
        public string Action { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? Description { get; set; }
    }
}
