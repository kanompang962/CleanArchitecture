using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CleanArchitecture.Application.Common;
using CleanArchitecture.Application.DTOs.Auth;

namespace CleanArchitecture.Application.Interfaces
{
    public interface IAuthService
    {
        Task<Result<AuthResultDto>> RegisterAsync(RegisterDto dto);
        Task<Result<AuthResultDto>> LoginAsync(LoginDto dto);
    }
}