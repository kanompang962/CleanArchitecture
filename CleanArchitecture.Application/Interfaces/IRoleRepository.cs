using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Application.DTOs.Roles;
using Microsoft.AspNetCore.Identity;

namespace CleanArchitecture.Application.Interfaces
{
    public interface IRoleRepository
    {
        Task<IList<IdentityRole>> GetRolesAsync();
        Task<IdentityRole?> GetRoleByNameAsync(string roleName);
        Task<IdentityRole?> GetRoleByIdAsync(string roleId);
        Task<bool> CreateRoleAsync(IdentityRole role);
        Task<IdentityResult> DeleteRoleByIdAsync(IdentityRole role);
    }
}