using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using CleanArchitecture.Application.Common;
using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Application.DTOs.Roles;
using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace CleanArchitecture.Application.Services
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IMapper _mapper;

        public RoleService(IRoleRepository roleRepository, IMapper mapper)
        {
            _roleRepository = roleRepository;
            _mapper = mapper;
        }

        public async Task<Result<RoleDto?>> CreateRoleAsync(RoleCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return Result<RoleDto?>.Fail("Role Name is required");
             
            var role = _mapper.Map<IdentityRole>(dto); // ใช้ ReverseMap
            var result = await _roleRepository.CreateRoleAsync(role);

            if (!result)
                return Result<RoleDto?>.Fail("Failed to create role. Role might already exist.");

            return Result<RoleDto?>.Ok(_mapper.Map<RoleDto>(role));
        }

        public async Task<Result<RoleDto?>> GetRoleByIdAsync(string roleId)
        {
            if (string.IsNullOrWhiteSpace(roleId)) 
                return Result<RoleDto?>.Fail("Role ID is required");

            var role = await _roleRepository.GetRoleByIdAsync(roleId);

            if (role == null)
                return Result<RoleDto?>.Fail("Role not found");

            return Result<RoleDto?>.Ok(_mapper.Map<RoleDto>(role));
        }

        public async Task<Result<RoleDto?>> GetRoleByNameAsync(string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName)) 
                return Result<RoleDto?>.Fail("Role Name is required");

            var role = await _roleRepository.GetRoleByNameAsync(roleName);
            if (role == null)
                return Result<RoleDto?>.Fail("Role not found");

            return Result<RoleDto?>.Ok(_mapper.Map<RoleDto>(role));
        }

        public async Task<IList<RoleDto>> GetRolesAsync()
        {
            var roles =  await _roleRepository.GetRolesAsync();
            return _mapper.Map<IList<RoleDto>>(roles);
        }

        public async Task<Result<RoleDto?>> DeleteRoleByIdAsync(string roleId)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(roleId)) 
                return Result<RoleDto?>.Fail("Role ID is required");

            var role = await _roleRepository.GetRoleByIdAsync(roleId);
            if(role == null)
                return Result<RoleDto?>.Fail("Role not found");
            
            var result = await _roleRepository.DeleteRoleByIdAsync(role);
            if (result == null)
                return Result<RoleDto?>.Fail("Failed to deleted role.");

            return Result<RoleDto?>.Ok(_mapper.Map<RoleDto>(role));
        }

        public async Task<Result<IList<string>>> GetRoleByUserAsync(UserDto user)
        {
            var userApp = _mapper.Map<ApplicationUser>(user);
            var roles = await _roleRepository.GetRoleByUserAsync(userApp);

            if (roles == null)
                return Result<IList<string>>.Fail("Role not found");

            return Result<IList<string>>.Ok(roles);
        }
    }
}