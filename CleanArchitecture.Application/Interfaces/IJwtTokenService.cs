using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using CleanArchitecture.Domain.Entities;

namespace CleanArchitecture.Application.Interfaces
{
    public interface IJwtTokenService
    {
        (string AccessToken, DateTime ExpiresAt) CreateAccessToken(Domain.Entities.ApplicationUser user, IList<string> roles);
        RefreshToken GenerateRefreshToken(string userId);
        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    }
}