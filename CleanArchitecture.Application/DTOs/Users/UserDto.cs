using Microsoft.AspNetCore.Identity;

namespace CleanArchitecture.Application.DTOs
{
    public class UserDto : IdentityUser
    {
        public required string FirstName { get; set; }           // ชื่อเต็ม
        public required string LastName { get; set; }           // ชื่อเต็ม
        public DateTime? DateOfBirth { get; set; }      // วันเกิด
        public string? Thumbnail { get; set; }  // รูป profile
        public string? Address { get; set; }            // ที่อยู่
        public string? Gender { get; set; }         // Male / Female / Other
        public bool IsActive { get; set; } = true; // สถานะใช้งาน
    }
}