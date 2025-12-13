using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using CleanArchitecture.Application.Common;
using CleanArchitecture.Application.DTOs.Auth;
using CleanArchitecture.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace CleanArchitecture.Api.Controllers
{
    [Route("api/[controller]")]
    public class AuthController : Controller
    {
       private readonly IAuthService _authService;
        public AuthController(
            IAuthService authService
        )
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<string>.FailureResponse(
                    message: "Validation failed",
                    errors: ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()
                ));
            }

            var result = await _authService.LoginAsync(dto);
            if (!result.Success)
                return Unauthorized(ApiResponse<string>.FailureResponse(message: result.Error!));

            Response.Cookies.Append("refreshToken", result.Data!.RefreshToken!, new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Strict,
                Path = "/",
                Expires = DateTimeOffset.UtcNow.AddDays(7)
            });
            // ❗ อย่าส่ง refresh token กลับไปใน body
            result.Data.RefreshToken = "";

            return Ok(ApiResponse<AuthResultDto>.SuccessResponse(result.Data!, "Login Successfully"));
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh()
        {
            // อ่าน refreshToken จาก Cookie
            var refreshToken = Request.Cookies["refreshToken"];
            if (refreshToken == null)
                return NotFound(ApiResponse<string>.FailureResponse(
                    message: "Refresh token is missing"
                ));
           
            var result = await _authService.RefreshAsync(refreshToken);
            if (!result.Success)
                return Unauthorized(ApiResponse<string>.FailureResponse(message: result.Error!));

            Response.Cookies.Append("refreshToken", result.Data!.RefreshToken!, new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Strict,
                Path = "/",
                Expires = DateTimeOffset.UtcNow.AddDays(7)
            });
            // ❗ อย่าส่ง refresh token กลับไปใน body
            result.Data.RefreshToken = "";
            
            return Ok(ApiResponse<AuthResultDto>.SuccessResponse(
                data: result.Data!,
                "Refresh Token successfully"
            ));
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var refreshToken = Request.Cookies["refreshToken"];
            if (refreshToken == null)
                return Ok(ApiResponse<string>.SuccessResponse("Already logged out"));

            await _authService.LogoutAsync(refreshToken);

            Response.Cookies.Delete("refreshToken");

            return Ok(ApiResponse<string>.SuccessResponse("Logged out successfully"));
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<string>.FailureResponse(
                    message: "Validation failed",
                    errors: ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()
                ));
            }
            var result = await _authService.RegisterAsync(dto);

            if (!result.Success)
                return BadRequest(ApiResponse<string>.FailureResponse(result.Error!));

            Response.Cookies.Append("refreshToken", result.Data!.RefreshToken!, new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Strict,
                Path = "/",
                Expires = DateTimeOffset.UtcNow.AddDays(7)
            });
            // ❗ อย่าส่ง refresh token กลับไปใน body
            result.Data.RefreshToken = "";

            return Ok(ApiResponse<AuthResultDto>.SuccessResponse(result.Data!, "Registered"));
        }
    }
}