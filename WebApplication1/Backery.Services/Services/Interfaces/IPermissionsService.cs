using System.Threading.Tasks;
using WebApplication2.Properties.DTOs;
using WebApplication2.Properties.Services;

namespace WebApplication2.Properties.Services.Interfaces
{
    public interface IPermissionsService
    {
        Task<ResultService<IEnumerable<PermissionDto>>> GetAllPermissionsAsync();
        Task<ResultService<PermissionDto>> CreatePermissionAsync(CreatePermissionDto createPermissionDto);
        Task<ResultService<bool>> DeletePermissionAsync(int id);
    }
}
