using IEEE_Backend_Final_Project.Domain.Entities;
using IEEE_Backend_Final_Project.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IEEE_Backend_Final_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SessionsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public SessionsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        //  هات كل السيشنز متاحة للكل
        [HttpGet]
        public IActionResult GetAll()
        {
            var sessions = _unitOfWork.Sessions.GetAll();
            return Ok(sessions);
        }

        //  إضافة سيشن جديدة للأدمن بس   
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create([FromBody] Session sessionEntity)
        {
            if (sessionEntity == null)
            {
                return BadRequest("Invalid session data.");
            }

            // هنا بضيف السيشن للداتا بيز
            _unitOfWork.Sessions.Add(sessionEntity);
            _unitOfWork.Complete();

            return Ok(new { message = "Session Created Successfully!", data = sessionEntity });
        }

        // 3. هات سيشن معينة بال id    
        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            var session = _unitOfWork.Sessions.GetById(id);
            if (session == null) return NotFound();
            return Ok(session);
        }
        // 4. حذف سيشن (Admin Only)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteSession(Guid id) // تعديل بسيط في اسم الميثود PascalCase
        {
            // 1. جلب السيشن بناءً على الـ Guid
            var sessionToDelete = _unitOfWork.Sessions.GetById(id);

            // 2. التحقق من وجودها (تعديل رسالة الخطأ عشان تعبر عن السيشن مش الإيفنت)
            if (sessionToDelete == null)
            {
                return NotFound("هذه السيشن غير موجودة أصلاً.");
            }

            try
            {
                // 3. حذف السيشن من الـ Repository
                _unitOfWork.Sessions.Delete(sessionToDelete);

                // 4. حفظ التغييرات نهائياً في الداتا بيز
                _unitOfWork.Complete();

                return Ok(new { Message = "تم حذف السيشن بنجاح! 🗑️" }); // إرجاع Object عشان الفرونت إند يقراه بسهولة
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ أثناء الحذف: {ex.Message}");
            }
        }
    }


}



