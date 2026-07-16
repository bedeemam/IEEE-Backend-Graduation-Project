using IEEE_Backend_Final_Project.Domain.Entities;
using IEEE_Backend_Final_Project.Infrastructure.Data;
using System;

namespace IEEE_Backend_Final_Project.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<ApplicationUser> Users { get; }
        IGenericRepository<Events> Events { get; }
        IGenericRepository<Session> Sessions { get; }
        IGenericRepository<Registration> Registrations { get; }
        IGenericRepository<Notification> Notifications { get; } 
        int Complete();
    }
}