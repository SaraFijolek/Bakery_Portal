using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Properties.DTOs
{
    public class RoleDto
    {
        public string RoleId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int UserCount { get; set; }
        public List<PermissionDto> Permissions { get; set; } = new();
    }

    public class CreateRoleDto
    {
        [Required(ErrorMessage = "Role name is required")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
    }

    public class UpdateRoleDto
    {
        [Required(ErrorMessage = "Role name is required")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
    }

    public class SetRolePermissionsDto
    {
        public List<int> PermissionIds { get; set; } = new();
    }
}
