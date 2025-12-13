using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CleanArchitecture.Application.Common;
using CleanArchitecture.Application.DTOs;

namespace CleanArchitecture.Application.Interfaces
{
    public interface IUserService
    {
        Task<IList<UserDto>> GetUsersAsync();
        Task<Result<UserDto?>> GetUserByIdAsync(string userId);
    }
}