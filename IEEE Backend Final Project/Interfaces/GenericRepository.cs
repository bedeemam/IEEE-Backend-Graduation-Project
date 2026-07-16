using IEEE_Backend_Final_Project.Infrastructure.Data;
using IEEE_Backend_Final_Project.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace IEEE_Backend_Final_Project.Interfaces
{
   
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly ApContext _context;

        public GenericRepository(ApContext context)
        {
            _context = context;
        }

        public IEnumerable<T> GetAll(params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _context.Set<T>();

            // لو فيه جداول تانية عاوزين نربطها (Include)
            if (includes != null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            return query.ToList();
        }

        public IEnumerable<T> GetAll()
        {
            return _context.Set<T>().ToList();
        }

        public T GetById(Guid id)
        {
            return _context.Set<T>().Find(id);
        }

        public T Find(Expression<Func<T, bool>> criteria)
        {
            return _context.Set<T>().FirstOrDefault(criteria);
        }

        public void Add(T entity)
        {
            _context.Set<T>().Add(entity);
        }

        public void Update(T entity)
        {
            _context.Set<T>().Update(entity);
        }

        public void Delete(T entity)
        {
            _context.Set<T>().Remove(entity);
        }
       
    }
}