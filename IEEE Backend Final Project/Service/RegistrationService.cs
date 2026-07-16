using IEEE_Backend_Final_Project.Application.Interfaces;
using IEEE_Backend_Final_Project.Domain.Entities;
using IEEE_Backend_Final_Project.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IEEE_Backend_Final_Project.Infrastructure.Services
{
    public class RegistrationService : IRegistrationService
    {
        private readonly IUnitOfWork _unitOfWork;

        public RegistrationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // 1. تسجيل المستخدم في السيشن
        public async Task<bool> RegisterUserForSessionAsync(Guid userId, Guid sessionId)
        {
            //   GetById(Guid id) 
            var session = _unitOfWork.Sessions.GetById(sessionId);
            if (session == null) return false;

            //  IEnumerable<T> GetAll() 
            var editRegistrations = _unitOfWork.Registrations.GetAll();

            var alreadyRegistered = editRegistrations
                .Any(r => r.UserId == userId && r.SessionId == sessionId && !r.IsCancelled);

            if (alreadyRegistered) return false;

            // إنشاء  التسجيل الجديد
            var registration = new Registration
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                SessionId = sessionId,
                RegisteredAt = DateTime.UtcNow,
                IsCancelled = false
            };

            _unitOfWork.Registrations.Add(registration);

            // حفظ التغييرات
            var result = _unitOfWork.Complete();
            return result > 0;
        }

        // 2. جلب كل المسجلين في سيشن معينة
        public async Task<IEnumerable<object>> GetRegistrationsForSessionAsync(Guid sessionId)
        {
            var allRegistrations = _unitOfWork.Registrations.GetAll(r => r.User);

            return allRegistrations
                .Where(r => r.SessionId == sessionId && !r.IsCancelled)
                .Select(r => new
                {
                    r.Id,
                    r.UserId,
                    UserEmail = r.User != null ? r.User.Email : "",
                    UserFullName = r.User != null ? r.User.FullName : "",
                    r.RegisteredAt
                }).ToList();
        }

        // 3. إلغاء التسجيل (Soft Delete)
        public async Task<bool> CancelRegistrationAsync(Guid registrationId)
        {
            // مطابقة مع GetById
            var registration = _unitOfWork.Registrations.GetById(registrationId);
            if (registration == null) return false;

            registration.IsCancelled = true;

            // مطابقة مع void Update(T entity)
            _unitOfWork.Registrations.Update(registration);

            var result = _unitOfWork.Complete();
            return result > 0;
        }
    }
}