using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CleanArchitecture.Application.Common;
using CleanArchitecture.Application.DTOs.Auth;
using CleanArchitecture.Domain.Entities;

namespace CleanArchitecture.Application.Interfaces
{
    public interface IAuthService
    {
        Task<Result<AuthResultDto>> RefreshAsync(string refreshToken);
        Task<Result<AuthResultDto>> RegisterAsync(RegisterDto dto);
        Task<Result<AuthResultDto>> LoginAsync(LoginDto dto);
        Task<Result<string>> LogoutAsync(string refreshToken);

        Task<RefreshToken?> GetByTokenAsync(string token);
    }
}