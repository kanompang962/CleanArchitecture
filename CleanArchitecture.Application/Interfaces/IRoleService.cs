using CleanArchitecture.Application.Common;
using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Application.DTOs.Roles;

namespace CleanArchitecture.Application.Interfaces
{
    public interface IRoleService
    {
        Task<IList<RoleDto>> GetRolesAsync();
        Task<Result<RoleDto?>> GetRoleByNameAsync(string roleName);
        Task<Result<RoleDto?>> GetRoleByIdAsync(string roleId);
        Task<Result<IList<string>>> GetRoleByUserAsync(UserDto user);
        Task<Result<RoleDto?>> CreateRoleAsync(RoleCreateDto dto);
        Task<Result<RoleDto?>> DeleteRoleByIdAsync(string roleId);
    }
}