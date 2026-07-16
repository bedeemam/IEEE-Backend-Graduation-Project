using System.Linq.Expressions;

namespace IEEE_Backend_Final_Project.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        // نجيب كل البيانات
        IEnumerable<T> GetAll();

        //  عنصر واحد بالـ Id
        T GetById(Guid id);

        // البحث بشرط معين
        T? Find(Expression<Func<T, bool>> criteria);

        // إضافة عنصر جديد
        void Add(T entity);

        // تعديل عنصر
        void Update(T entity);

        // مسح عنصر
        void Delete(T entity);

        //علشان اعرف اعرض الايفنت بالسيشن بتاعته
        IEnumerable<T> GetAll(params Expression<Func<T, object>>[] includes);
    }
}