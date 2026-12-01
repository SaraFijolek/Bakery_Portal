using System.Threading.Tasks;
using WebApplication2.Properties.DTOs;
using WebApplication2.Properties.Services;

namespace WebApplication2.Properties.Services.Interfaces
{
    public interface IRolesService
    {
        Task<ResultService<IEnumerable<RoleDto>>> GetAllRolesAsync();
        Task<ResultService<RoleDto>> GetRoleAsync(string id);
        Task<ResultService<RoleDto>> CreateRoleAsync(CreateRoleDto createRoleDto);
        Task<ResultService<RoleDto>> UpdateRoleAsync(string id, UpdateRoleDto updateRoleDto);
        Task<ResultService<bool>> DeleteRoleAsync(string id);
        Task<ResultService<RoleDto>> SetRolePermissionsAsync(string id, SetRolePermissionsDto setRolePermissionsDto);
    }
}
