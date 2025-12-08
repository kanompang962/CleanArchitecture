using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.DTOs.Roles
{
    public class RoleCreateDto
    {
        [Required(ErrorMessage = "Role name is required")]
        public required string Name { get; set; }
    }
}