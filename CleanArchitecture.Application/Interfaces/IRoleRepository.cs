using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Application.DTOs.Roles;
using Microsoft.AspNetCore.Identity;

namespace CleanArchitecture.Application.Interfaces
{
    public interface IRoleRepository
    {
        Task<IList<IdentityRole>> GetRolesAsync();
        Task<IdentityRole?> GetRoleByNameAsync(string name);
        Task<bool> CreateRoleAsync(IdentityRole role);
    }
}