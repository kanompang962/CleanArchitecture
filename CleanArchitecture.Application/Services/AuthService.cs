
using AutoMapper;
using CleanArchitecture.Application.Common;
using CleanArchitecture.Application.DTOs.Auth;
using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace CleanArchitecture.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IAuthRepository _authRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IJwtTokenService _jwtTokenService; // helper to create JWT
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        public AuthService(            
            IUserRepository userRepository,
            IRoleRepository roleRepository,
            IAuthRepository authRepository,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IJwtTokenService jwtTokenService,
            IConfiguration configuration,
            IMapper mapper
        )
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _authRepository = authRepository;
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtTokenService = jwtTokenService;
            _configuration = configuration;
            _mapper = mapper;
        }

        public async Task<RefreshToken?> GetByTokenAsync(string token)
        {
            return await _authRepository.GetByTokenAsync(token);
        }

        public async Task<Result<AuthResultDto>> LoginAsync(LoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.UserNameOrEmail) || string.IsNullOrWhiteSpace(dto.Password))
                return Result<AuthResultDto>.Fail("Username and password are required");

            var user = await _userRepository.GetUserByNameAsync(dto.UserNameOrEmail)
                ?? await _userRepository.GetUserByEmailAsync(dto.UserNameOrEmail);

            if (user == null)
                return Result<AuthResultDto>.Fail("Invalid credentials UserName or Email");

            // var passwordValid = await _userRepository.CheckPasswordAsync(user, dto.Password);
            var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false);
            if (!result.Succeeded)
                return Result<AuthResultDto>.Fail("Invalid email or password");

            if (!result.Succeeded)
                return Result<AuthResultDto>.Fail("Invalid credentials password");

            var roles = await _userManager.GetRolesAsync(user);

            var (accessToken, expiresAt) = _jwtTokenService.CreateAccessToken(user, roles);
            var refreshToken = _jwtTokenService.GenerateRefreshToken(user.Id);
                
            await _authRepository.SaveAsync(refreshToken);

            return Result<AuthResultDto>.Ok(new AuthResultDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token,
                ExpiresAt = expiresAt,
                UserId = refreshToken.UserId,
                Email = user.Email!,
                UserName = user.UserName!
            });
        }

        public async Task<Result<string>> LogoutAsync(string refreshToken)
        {
            var token = await _authRepository.GetByTokenAsync(refreshToken);
            if (token == null)
                return Result<string>.Ok("Already logged out (Invalid refresh token)");

            if (token.RevokedAt != null)
                return Result<string>.Ok("Already logged out (Refresh token revoked)");

            token.RevokedAt = DateTime.UtcNow;
            await _authRepository.RevokeAsync(token);
            return Result<string>.Ok("Logout Successfuly");
        }

        public async Task<Result<AuthResultDto>> RefreshAsync(string refreshToken)
        {
            var token = await _authRepository.GetByTokenAsync(refreshToken);

            if (token == null)
                return Result<AuthResultDto>.Fail("Invalid refresh token");

            if (token.ExpiresAt < DateTime.UtcNow)
                return Result<AuthResultDto>.Fail("Refresh token expired");

            if (token.RevokedAt != null)
                return Result<AuthResultDto>.Fail("Refresh token revoked");

            var user = await _userRepository.GetUserByIdAsync(token.UserId);

            if (user == null)
                return Result<AuthResultDto>.Fail("User not found");

            // revoke old token
            token.RevokedAt = DateTime.UtcNow;

            var roles = await _roleRepository.GetRoleByUserAsync(user);
            var (accessToken, expiresAt) = _jwtTokenService.CreateAccessToken(user, roles);
            var newRefreshToken = _jwtTokenService.GenerateRefreshToken(user.Id);

            await _authRepository.SaveAsync(newRefreshToken);
            await _authRepository.RevokeAsync(token);
            return Result<AuthResultDto>.Ok(new AuthResultDto
            {
                AccessToken = accessToken,
                RefreshToken = newRefreshToken.Token,
                ExpiresAt = expiresAt,
                UserId = newRefreshToken.UserId,
                Email = user.Email!,
                UserName = user.UserName!
            });
        }

        public async Task<Result<AuthResultDto>> RegisterAsync(RegisterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.UserName) || string.IsNullOrWhiteSpace(dto.Password))
                return Result<AuthResultDto>.Fail("Username and password are required");

            var existingByName = await _userRepository.GetUserByNameAsync(dto.UserName);
            if (existingByName != null)
                return Result<AuthResultDto>.Fail("Username already taken");

            var existingByEmail = await _userRepository.GetUserByEmailAsync(dto.Email);
            if (existingByEmail != null)
                return Result<AuthResultDto>.Fail("Email already registered");

            var user = _mapper.Map<ApplicationUser>(dto);

            var createResult = await _userRepository.CreateUserAsync(user, dto.Password);
            if (!createResult.Succeeded)
            {
                var error = string.Join("; ", createResult.Errors.Select(e => e.Description));
                return Result<AuthResultDto>.Fail(error);
            }
            // ✅ ดึง roles
            var userCreate = await _userRepository.GetUserByNameAsync(dto.UserName);
            var roles = await _roleRepository.GetRoleByUserAsync(userCreate!);

            var (accessToken, expiresAt) = _jwtTokenService.CreateAccessToken(user, roles);
            var refreshToken = _jwtTokenService.GenerateRefreshToken(userCreate!.Id);
            await _authRepository.SaveAsync(refreshToken);

            return Result<AuthResultDto>.Ok(new AuthResultDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token,
                ExpiresAt = expiresAt,
                UserId = refreshToken.UserId,
                Email = userCreate.Email!,
                UserName = userCreate.UserName!
            });
        }

    }
}