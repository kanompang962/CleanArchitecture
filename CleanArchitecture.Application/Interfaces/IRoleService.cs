using CleanArchitecture.Application.Common;
using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Application.DTOs.Roles;

namespace CleanArchitecture.Application.Interfaces
{
    public interface IRoleService
    {
        Task<IList<RoleDto>> GetRolesAsync();
        Task<Result<RoleDto?>> GetRoleByNameAsync(string name);
        Task<Result<RoleDto?>> CreateRoleAsync(RoleCreateDto dto);
    }
}