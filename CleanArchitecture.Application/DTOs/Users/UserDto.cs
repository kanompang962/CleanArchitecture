
namespace CleanArchitecture.Application.DTOs
{
    public class UserDto
    {
        public required string Id { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? FirstName { get; set; }           // ชื่อเต็ม
        public string? LastName { get; set; }           // ชื่อเต็ม
        public DateTime? DateOfBirth { get; set; }      // วันเกิด
        public string? Thumbnail { get; set; }  // รูป profile
        public string? Address { get; set; }            // ที่อยู่
        public string? Gender { get; set; }         // Male / Female / Other
        public bool IsActive { get; set; } // สถานะใช้งาน
    }
}