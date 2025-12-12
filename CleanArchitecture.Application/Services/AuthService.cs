using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IJwtTokenService _jwtTokenService; // helper to create JWT
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        public AuthService(            
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IJwtTokenService jwtTokenService,
            IConfiguration configuration,
            IMapper mapper
        )
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtTokenService = jwtTokenService;
            _configuration = configuration;
            _mapper = mapper;
        }

        public Task<Result<AuthResultDto>> LoginAsync(LoginDto dto)
        {
            throw new NotImplementedException();
        }

        public async Task<Result<AuthResultDto>> RegisterAsync(RegisterDto dto)
        {
             if (string.IsNullOrWhiteSpace(dto.UserName) || string.IsNullOrWhiteSpace(dto.Password))
                return Result<AuthResultDto>.Fail("Username and password are required");

            var existingByName = await _userManager.FindByNameAsync(dto.UserName);
            if (existingByName != null)
                return Result<AuthResultDto>.Fail("Username already taken");

            var existingByEmail = await _userManager.FindByEmailAsync(dto.Email);
            if (existingByEmail != null)
                return Result<AuthResultDto>.Fail("Email already registered");

            // var user = new ApplicationUser
            // {
            //     UserName = dto.UserName,
            //     Email = dto.Email
            // };

            var user = _mapper.Map<ApplicationUser>(dto);

            var createResult = await _userManager.CreateAsync(user, dto.Password);
            if (!createResult.Succeeded)
            {
                var error = string.Join("; ", createResult.Errors.Select(e => e.Description));
                return Result<AuthResultDto>.Fail(error);
            }

            // Optionally add roles, claims etc.

            var token = _jwtTokenService.CreateToken(user);
            return Result<AuthResultDto>.Ok(new AuthResultDto
            {
                Token = token.Token,
                ExpiresAt = token.ExpiresAt
            });
        }
    }
}