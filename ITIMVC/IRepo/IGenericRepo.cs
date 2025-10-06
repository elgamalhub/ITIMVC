using ITIMVC.Models;
using System.Linq.Expressions;

namespace ITIMVC.IRepo
{
    public interface IGenericRepo<T> where T : class
    {
        IEnumerable<T> GetAll(params Expression<Func<T, object>>[] includes);
        T? Get(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes);
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        void Save();
    }
}
