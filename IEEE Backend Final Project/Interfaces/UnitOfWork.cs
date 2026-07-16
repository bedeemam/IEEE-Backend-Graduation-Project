using IEEE_Backend_Final_Project.Domain.Entities;
using IEEE_Backend_Final_Project.Infrastructure.Data;
using IEEE_Backend_Final_Project.Interfaces;

namespace IEEE_Backend_Final_Project.Infrastructure.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApContext _context;

        public IGenericRepository<ApplicationUser> Users { get; private set; }
        public IGenericRepository<Events> Events { get; private set; }
        public IGenericRepository<Session> Sessions { get; private set; }
        public IGenericRepository<Registration> Registrations { get; private set; }

        // 🚨 1. ضفنا الـ Property دي هنا عشان تطابق الـ Interface
        public IGenericRepository<Notification> Notifications { get; private set; }

        public UnitOfWork(ApContext context)
        {
            _context = context;

            Users = new GenericRepository<ApplicationUser>(_context);
            Events = new GenericRepository<Events>(_context);
            Sessions = new GenericRepository<Session>(_context);
            Registrations = new GenericRepository<Registration>(_context);

            // 🚨 2. عملنا الـ Initialization ليها هنا عشان تربط مع الـ DbContext
            Notifications = new GenericRepository<Notification>(_context);
        }

        public int Complete()
        {
            return _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}