using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using CleanArchitecture.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace CleanArchitecture.Api.Controllers
{
    [Route("[controller]")]
    public class HealthController : Controller
    {
        private readonly AppDbContext _context;

        public HealthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("db")]
        public async Task<IActionResult> CheckDatabase()
        {
            try
            {
                // ทดสอบเชื่อมต่อ
                var canConnect = await _context.Database.CanConnectAsync();
                
                if (canConnect)
                {
                    return Ok(new { 
                        message = "Database connected successfully",
                        timestamp = DateTime.UtcNow 
                    });
                }
                
                return StatusCode(500, new { message = "Cannot connect to database" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { 
                    message = "Database connection failed", 
                    error = ex.Message,
                    innerError = ex.InnerException?.Message 
                });
            }
        }
    }
}