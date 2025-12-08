using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using CleanArchitecture.Application.Common;
using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Application.DTOs.Roles;
using CleanArchitecture.Application.Interfaces;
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
                return Result<RoleDto?>.Fail("Role name cannot be empty");
             
            var role = _mapper.Map<IdentityRole>(dto); // ใช้ ReverseMap
            var result = await _roleRepository.CreateRoleAsync(role);

            if (!result)
                return Result<RoleDto?>.Fail("Failed to create role. Role might already exist.");

            return Result<RoleDto?>.Ok(_mapper.Map<RoleDto>(role));
        }

        public async Task<Result<RoleDto?>> GetRoleByNameAsync(string name)
        {
            var role = await _roleRepository.GetRoleByNameAsync(name);
            if (role == null)
                return Result<RoleDto?>.Fail("Role not found");
            return Result<RoleDto?>.Ok(_mapper.Map<RoleDto>(role));
        }

        public async Task<IList<RoleDto>> GetRolesAsync()
        {
            var roles =  await _roleRepository.GetRolesAsync();
            return _mapper.Map<IList<RoleDto>>(roles);
        }
    }
}