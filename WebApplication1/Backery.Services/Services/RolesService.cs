using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Properties.Data;
using WebApplication2.Properties.DTOs;
using WebApplication2.Properties.Models;
using WebApplication2.Properties.Services.Interfaces;

namespace WebApplication2.Properties.Services
{
    public class RolesService : IRolesService
    {
        private static readonly string[] ProtectedRoles = { "Admin", "User" };

        private readonly AppDbContext _context;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<User> _userManager;

        public RolesService(AppDbContext context, RoleManager<IdentityRole> roleManager, UserManager<User> userManager)
        {
            _context = context;
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public async Task<ResultService<IEnumerable<RoleDto>>> GetAllRolesAsync()
        {
            try
            {
                var roles = await _roleManager.Roles.OrderBy(r => r.Name).ToListAsync();
                var dtos = new List<RoleDto>();

                foreach (var role in roles)
                    dtos.Add(await BuildRoleDtoAsync(role));

                return ResultService<IEnumerable<RoleDto>>.GoodResult(
                    "Roles retrieved successfully",
                    200,
                    dtos);
            }
            catch (Exception ex)
            {
                return ResultService<IEnumerable<RoleDto>>.BadResult(
                    "Failed to retrieve roles",
                    500,
                    new List<string> { ex.Message });
            }
        }

        public async Task<ResultService<RoleDto>> GetRoleAsync(string id)
        {
            try
            {
                var role = await _roleManager.FindByIdAsync(id);
                if (role == null)
                    return ResultService<RoleDto>.BadResult($"Role with ID {id} not found", 404);

                return ResultService<RoleDto>.GoodResult(
                    "Role retrieved successfully",
                    200,
                    await BuildRoleDtoAsync(role));
            }
            catch (Exception ex)
            {
                return ResultService<RoleDto>.BadResult(
                    "Failed to retrieve role",
                    500,
                    new List<string> { ex.Message });
            }
        }

        public async Task<ResultService<RoleDto>> CreateRoleAsync(CreateRoleDto createRoleDto)
        {
            try
            {
                if (await _roleManager.RoleExistsAsync(createRoleDto.Name))
                    return ResultService<RoleDto>.BadResult(
                        $"Role '{createRoleDto.Name}' already exists",
                        409);

                var role = new IdentityRole(createRoleDto.Name);
                var result = await _roleManager.CreateAsync(role);

                if (!result.Succeeded)
                    return ResultService<RoleDto>.BadResult(
                        "Failed to create role",
                        400,
                        result.Errors.Select(e => e.Description).ToList());

                return ResultService<RoleDto>.GoodResult(
                    "Role created successfully",
                    201,
                    await BuildRoleDtoAsync(role));
            }
            catch (Exception ex)
            {
                return ResultService<RoleDto>.BadResult(
                    "Failed to create role",
                    500,
                    new List<string> { ex.Message });
            }
        }

        public async Task<ResultService<RoleDto>> UpdateRoleAsync(string id, UpdateRoleDto updateRoleDto)
        {
            try
            {
                var role = await _roleManager.FindByIdAsync(id);
                if (role == null)
                    return ResultService<RoleDto>.BadResult($"Role with ID {id} not found", 404);

                if (ProtectedRoles.Contains(role.Name, StringComparer.OrdinalIgnoreCase))
                    return ResultService<RoleDto>.BadResult(
                        "Nie można zmienić nazwy roli systemowej",
                        403);

                if (await _roleManager.RoleExistsAsync(updateRoleDto.Name) &&
                    !string.Equals(role.Name, updateRoleDto.Name, StringComparison.OrdinalIgnoreCase))
                    return ResultService<RoleDto>.BadResult(
                        $"Role '{updateRoleDto.Name}' already exists",
                        409);

                role.Name = updateRoleDto.Name;
                role.NormalizedName = updateRoleDto.Name.ToUpperInvariant();

                var result = await _roleManager.UpdateAsync(role);
                if (!result.Succeeded)
                    return ResultService<RoleDto>.BadResult(
                        "Failed to update role",
                        400,
                        result.Errors.Select(e => e.Description).ToList());

                return ResultService<RoleDto>.GoodResult(
                    "Role updated successfully",
                    200,
                    await BuildRoleDtoAsync(role));
            }
            catch (Exception ex)
            {
                return ResultService<RoleDto>.BadResult(
                    "Failed to update role",
                    500,
                    new List<string> { ex.Message });
            }
        }

        public async Task<ResultService<bool>> DeleteRoleAsync(string id)
        {
            try
            {
                var role = await _roleManager.FindByIdAsync(id);
                if (role == null)
                    return ResultService<bool>.BadResult($"Role with ID {id} not found", 404, null, false);

                if (ProtectedRoles.Contains(role.Name, StringComparer.OrdinalIgnoreCase))
                    return ResultService<bool>.BadResult(
                        "Nie można usunąć roli systemowej",
                        403, null, false);

                var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name);
                if (usersInRole.Any())
                    return ResultService<bool>.BadResult(
                        "Nie można usunąć roli, która jest przypisana do użytkowników",
                        409, null, false);

                var result = await _roleManager.DeleteAsync(role);
                if (!result.Succeeded)
                    return ResultService<bool>.BadResult(
                        "Failed to delete role",
                        400,
                        result.Errors.Select(e => e.Description).ToList(),
                        false);

                return ResultService<bool>.GoodResult("Role deleted successfully", 200, true);
            }
            catch (Exception ex)
            {
                return ResultService<bool>.BadResult(
                    "Failed to delete role",
                    500,
                    new List<string> { ex.Message },
                    false);
            }
        }

        public async Task<ResultService<RoleDto>> SetRolePermissionsAsync(string id, SetRolePermissionsDto setRolePermissionsDto)
        {
            try
            {
                var role = await _roleManager.FindByIdAsync(id);
                if (role == null)
                    return ResultService<RoleDto>.BadResult($"Role with ID {id} not found", 404);

                var requestedIds = setRolePermissionsDto.PermissionIds.Distinct().ToList();
                var validIds = await _context.Permissions
                    .Where(p => requestedIds.Contains(p.PermissionId))
                    .Select(p => p.PermissionId)
                    .ToListAsync();

                var existing = await _context.RolePermissions
                    .Where(rp => rp.RoleId == id)
                    .ToListAsync();

                _context.RolePermissions.RemoveRange(existing);

                foreach (var permissionId in validIds)
                    _context.RolePermissions.Add(new RolePermission { RoleId = id, PermissionId = permissionId });

                await _context.SaveChangesAsync();

                return ResultService<RoleDto>.GoodResult(
                    "Role permissions updated successfully",
                    200,
                    await BuildRoleDtoAsync(role));
            }
            catch (Exception ex)
            {
                return ResultService<RoleDto>.BadResult(
                    "Failed to update role permissions",
                    500,
                    new List<string> { ex.Message });
            }
        }

        private async Task<RoleDto> BuildRoleDtoAsync(IdentityRole role)
        {
            var permissions = await _context.RolePermissions
                .Where(rp => rp.RoleId == role.Id)
                .Include(rp => rp.Permission)
                .OrderBy(rp => rp.Permission.Resource)
                .ThenBy(rp => rp.Permission.Action)
                .Select(rp => new PermissionDto
                {
                    PermissionId = rp.Permission.PermissionId,
                    Resource = rp.Permission.Resource,
                    Action = rp.Permission.Action,
                    Description = rp.Permission.Description
                })
                .ToListAsync();

            var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name);

            return new RoleDto
            {
                RoleId = role.Id,
                Name = role.Name,
                UserCount = usersInRole.Count,
                Permissions = permissions
            };
        }
    }
}
