using IEEE_Backend_Final_Project.Application.Interfaces;
using IEEE_Backend_Final_Project.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace IEEE_Backend_Final_Project.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegistrationsController : ControllerBase
    {
        private readonly IRegistrationService _registrationService;

        public RegistrationsController(IRegistrationService registrationService)
        {
            _registrationService = registrationService;
        }

        // حجز سيشن
        // POST: api/Registrations/register
        [HttpPost("register")]
        [Authorize] // ✅ لازم يكون logged in
        public async Task<IActionResult> RegisterUser([FromBody] RegisterRequestDto model)
        {
            if (model == null) return BadRequest("بيانات الطلب غير صالحة");

            // ✅ FIX: بناخد الـ userId من الـ JWT Token مباشرة
            // عشان نضمن إن الـ userId صح وموجود في الـ database
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)
                           ?? User.FindFirst("sub")
                           ?? User.FindFirst("nameid")
                           ?? User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");

            if (userIdClaim == null)
                return Unauthorized("تعذر التعرف على المستخدم من التوكن");

            if (!Guid.TryParse(userIdClaim.Value, out var userId))
                return BadRequest($"معرف المستخدم غير صالح: {userIdClaim.Value}");

            var success = await _registrationService.RegisterUserForSessionAsync(userId, model.SessionId);

            if (!success)
                return BadRequest("فشل التسجيل. قد تكون مسجلاً بالفعل أو السيشن غير موجود.");

            return Ok(new { message = "تم التسجيل في السيشن بنجاح! 🎉" });
        }

        // جلب المسجلين في سيشن معينة
        // GET: api/Registrations/session/{sessionId}
        [HttpGet("session/{sessionId}")]
        public async Task<IActionResult> GetSessionRegistrations(Guid sessionId)
        {
            var registrations = await _registrationService.GetRegistrationsForSessionAsync(sessionId);
            return Ok(registrations);
        }

        // إلغاء الحجز
        // PUT: api/Registrations/cancel/{id}
        [HttpPut("cancel/{id}")]
        public async Task<IActionResult> CancelRegistration(Guid id)
        {
            var success = await _registrationService.CancelRegistrationAsync(id);
            if (!success) return NotFound("لم يتم العثور على حجز بهذا المعرف");

            return Ok(new { message = "تم إلغاء الحجز بنجاح." });
        }
    }

    public class RegisterRequestDto
    {
        // ✅ userId اتشال من الـ body — دلوقتي بييجي من الـ Token تلقائياً
        public Guid SessionId { get; set; }
    }
}
