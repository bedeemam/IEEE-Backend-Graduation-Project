using IEEE_Backend_Final_Project.Domain.Entities;
using IEEE_Backend_Final_Project.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IEEE_Backend_Final_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public EventsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // 1. عرض كل الإيفنتات
        [HttpGet]
        public IActionResult GetAll()
        {
            var events = _unitOfWork.Events.GetAll();
            return Ok(events);
        }

        // 2. إضافة إيفنت جديد (Admin Only)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult CreateEvent([FromBody] Events eventEntity)
        {
            if (eventEntity == null)
            {
                return BadRequest("بيانات الإيفنت غير صالحة.");
            }

            try
            {
                _unitOfWork.Events.Add(eventEntity);
                _unitOfWork.Complete();
                return Ok(new { message = "تم إنشاء الإيفنت بنجاح!", data = eventEntity });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ داخلي: {ex.Message}");
            }
        }

        // 3. تعديل إيفنت موجود (Admin Only)
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult UpdateEvent(Guid id, [FromBody] Events updatedEvent)
        {
            var existingEvent = _unitOfWork.Events.GetById(id);

            if (existingEvent == null)
            {
                return NotFound("الإيفنت ده مش موجود عشان يتعدل.");
            }

            try
            {
                existingEvent.Title = updatedEvent.Title;
                existingEvent.Description = updatedEvent.Description;
                existingEvent.Location = updatedEvent.Location;
                existingEvent.StartDate = updatedEvent.StartDate;
                existingEvent.EndDate = updatedEvent.EndDate;


                _unitOfWork.Complete(); // الـ Entity Framework هيحدث البيانات تلقائياً
                return Ok(new { message = "تم التعديل بنجاح!", data = existingEvent });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ أثناء التعديل: {ex.Message}");
            }
        }

        // 4. حذف إيفنت (Admin Only)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteEvent(Guid id)
        {
            var eventToDelete = _unitOfWork.Events.GetById(id);

            if (eventToDelete == null)
            {
                return NotFound("الإيفنت ده مش موجود أصلاً.");
            }

            try
            {
                _unitOfWork.Events.Delete(eventToDelete);
                _unitOfWork.Complete();
                return Ok("تم الحذف بنجاح!");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ أثناء الحذف: {ex.Message}");
            }
        }
    }
}