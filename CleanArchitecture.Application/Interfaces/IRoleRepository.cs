
using CleanArchitecture.Application.DTOs;

namespace CleanArchitecture.Application.Interfaces
{
    public interface IRoleRepository
    {
        Task<IList<RoleDto>> GetRolesAsync();
    }
}