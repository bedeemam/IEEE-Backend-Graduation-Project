using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using IEEE_Backend_Final_Project.Domain.Entities;

namespace IEEE_Backend_Final_Project.Application.Interfaces
{
    public interface IRegistrationService
    {
        Task<bool> RegisterUserForSessionAsync(Guid userId, Guid sessionId);
        Task<IEnumerable<object>> GetRegistrationsForSessionAsync(Guid sessionId);
        Task<bool> CancelRegistrationAsync(Guid registrationId);
    }
}