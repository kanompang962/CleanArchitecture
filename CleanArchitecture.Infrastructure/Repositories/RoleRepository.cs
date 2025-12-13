
using AutoMapper;
using AutoMapper.QueryableExtensions;
using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Application.DTOs.Roles;
using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Infrastructure.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly RoleManager<IdentityRole> _roleManager;
       private readonly UserManager<ApplicationUser> _userManager;

        public RoleRepository(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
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

        public async Task<IList<string>> GetRoleByUserAsync(ApplicationUser user)
        {
            return await _userManager.GetRolesAsync(user);
        }
    }
}