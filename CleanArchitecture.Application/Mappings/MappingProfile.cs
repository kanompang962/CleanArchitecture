using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Application.DTOs.Auth;
using CleanArchitecture.Application.DTOs.Roles;
using CleanArchitecture.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace CleanArchitecture.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // CreateMap<IdentityRole, RoleDto>().ReverseMap();
            
            // IdentityRole --> RoleDto (Entity -> DTO)
            CreateMap<IdentityRole, RoleDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id ?? string.Empty))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name ?? string.Empty))
                .ForMember(dest => dest.NormalizedName, opt => opt.MapFrom(src => src.NormalizedName ?? string.Empty));

            // RoleCreateDto --> IdentityRole (DTO -> Entity)
            CreateMap<RoleCreateDto, IdentityRole>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name));

            // Register
            CreateMap<RegisterDto, ApplicationUser>();

            // IdentityRole --> ApplicationUser (Entity -> DTO)
            CreateMap<ApplicationUser, UserDto>();
        }
            
    }
}