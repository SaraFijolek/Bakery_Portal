using Microsoft.EntityFrameworkCore;
using WebApplication2.Properties.Data;
using WebApplication2.Properties.DTOs;
using WebApplication2.Properties.Models;
using WebApplication2.Properties.Services.Interfaces;

namespace WebApplication2.Properties.Services
{
    public class PermissionsService : IPermissionsService
    {
        private readonly AppDbContext _context;

        public PermissionsService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ResultService<IEnumerable<PermissionDto>>> GetAllPermissionsAsync()
        {
            try
            {
                var permissions = await _context.Permissions
                    .OrderBy(p => p.Resource)
                    .ThenBy(p => p.Action)
                    .Select(p => new PermissionDto
                    {
                        PermissionId = p.PermissionId,
                        Resource = p.Resource,
                        Action = p.Action,
                        Description = p.Description
                    })
                    .ToListAsync();

                return ResultService<IEnumerable<PermissionDto>>.GoodResult(
                    "Permissions retrieved successfully",
                    200,
                    permissions);
            }
            catch (Exception ex)
            {
                return ResultService<IEnumerable<PermissionDto>>.BadResult(
                    "Failed to retrieve permissions",
                    500,
                    new List<string> { ex.Message });
            }
        }

        public async Task<ResultService<PermissionDto>> CreatePermissionAsync(CreatePermissionDto createPermissionDto)
        {
            try
            {
                var exists = await _context.Permissions.AnyAsync(p =>
                    p.Resource == createPermissionDto.Resource && p.Action == createPermissionDto.Action);

                if (exists)
                {
                    return ResultService<PermissionDto>.BadResult(
                        $"Permission {createPermissionDto.Resource}.{createPermissionDto.Action} already exists",
                        409);
                }

                var permission = new Permission
                {
                    Resource = createPermissionDto.Resource,
                    Action = createPermissionDto.Action,
                    Description = createPermissionDto.Description
                };

                _context.Permissions.Add(permission);
                await _context.SaveChangesAsync();

                var dto = new PermissionDto
                {
                    PermissionId = permission.PermissionId,
                    Resource = permission.Resource,
                    Action = permission.Action,
                    Description = permission.Description
                };

                return ResultService<PermissionDto>.GoodResult(
                    "Permission created successfully",
                    201,
                    dto);
            }
            catch (Exception ex)
            {
                return ResultService<PermissionDto>.BadResult(
                    "Failed to create permission",
                    500,
                    new List<string> { ex.Message });
            }
        }

        public async Task<ResultService<bool>> DeletePermissionAsync(int id)
        {
            try
            {
                var permission = await _context.Permissions.FindAsync(id);

                if (permission == null)
                {
                    return ResultService<bool>.BadResult(
                        $"Permission with ID {id} not found",
                        404,
                        null,
                        false);
                }

                _context.Permissions.Remove(permission);
                await _context.SaveChangesAsync();

                return ResultService<bool>.GoodResult(
                    "Permission deleted successfully",
                    200,
                    true);
            }
            catch (Exception ex)
            {
                return ResultService<bool>.BadResult(
                    "Failed to delete permission",
                    500,
                    new List<string> { ex.Message },
                    false);
            }
        }
    }
}
