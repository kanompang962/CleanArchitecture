
using AutoMapper;
using AutoMapper.QueryableExtensions;
using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Application.DTOs.Roles;
using CleanArchitecture.Application.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Infrastructure.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly RoleManager<IdentityRole> _roleManager;

        public RoleRepository(RoleManager<IdentityRole> roleManager)
        {
            _roleManager = roleManager;
        }

        public async Task<IList<IdentityRole>> GetRolesAsync()
        {
            return await _roleManager.Roles.ToListAsync();
        }

        public async Task<bool> CreateRoleAsync(IdentityRole role)
        {
            var result = await _roleManager.CreateAsync(role);
            return result.Succeeded;
        }

        public async Task<IdentityRole?> GetRoleByNameAsync(string name)
        {
            var normalized = name.ToUpper();
            return await _roleManager.Roles.Where(r => r.NormalizedName == normalized).FirstOrDefaultAsync();
        }

        public async Task<IdentityRole?> GetRoleByIdAsync(string roleId)
        {
            return await _roleManager.Roles.Where(r => r.Id == roleId).FirstOrDefaultAsync();
        }
        
        public async Task<IdentityResult> DeleteRoleByIdAsync(IdentityRole role)
        {
            return await _roleManager.DeleteAsync(role);
        }
    }
}