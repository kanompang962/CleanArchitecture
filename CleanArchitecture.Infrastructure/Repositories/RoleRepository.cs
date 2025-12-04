
using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Application.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace CleanArchitecture.Infrastructure.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly RoleManager<IdentityRole> _roleManager;

        public RoleRepository(RoleManager<IdentityRole> roleManager)
        {
            _roleManager = roleManager;
        }

        public Task<IList<RoleDto>> GetRolesAsync()
        {
            var roles = _roleManager.Roles.ToList();
            var roleDtos = roles.Select(r => new RoleDto
            {
                Name = r.Name!,
                NormalizedName = r.NormalizedName!
            }).ToList();

            return Task.FromResult((IList<RoleDto>)roleDtos);
        }
    }
}