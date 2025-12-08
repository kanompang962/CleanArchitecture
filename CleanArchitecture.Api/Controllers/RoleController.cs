using CleanArchitecture.Application.Common;
using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Application.DTOs.Roles;
using CleanArchitecture.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitecture.Api.Controllers
{
    [Route("api/[controller]")]
    public class RoleController : Controller
    {
        private readonly IRoleService _roleService;
        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRoles()
        {
            var roles = await _roleService.GetRolesAsync();
            return Ok(ApiResponse<IList<RoleDto>>.SuccessResponse(
                data: roles,
                message: "Roles retrieved successfully"
            ));
        
        }

        [HttpGet("{name}")]
        public async Task<IActionResult> GetRoleById(string name)
        {
            var result = await _roleService.GetRoleByNameAsync(name);
            
            if (!result.Success)
            return NotFound(ApiResponse<string>.FailureResponse(
                message: result.Error!
            ));

            return Ok(ApiResponse<RoleDto>.SuccessResponse(
                data: result.Data!,
                message: "Role retrieved successfully"
            ));
        }

        [HttpPost]
        public async Task<IActionResult> CreateRole([FromBody] RoleCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<string>.FailureResponse(
                    message: "Validation failed",
                    errors: ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()
                ));
            } 
            // ส่ง DTO ทั้งก้อน
            var result = await _roleService.CreateRoleAsync(dto);
            
            if (!result.Success)
            {
                return BadRequest(ApiResponse<string>.FailureResponse(
                    message: result.Error!
                ));
            }
            
            return CreatedAtAction(
                nameof(GetRoleById),
                new { name = dto.Name },
                ApiResponse<string>.SuccessResponse(
                    data: dto.Name,
                    message: "Role created successfully"
                )
            );
        }
    }
}