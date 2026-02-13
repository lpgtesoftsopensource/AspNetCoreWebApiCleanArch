using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CleanArchApi.Domain.Interfaces.Base
{
    public interface IBaseRepository<T> where T:class
    {
        IReadOnlyList<T> GetAll();
        T GetById(int id);
        T Add (T entity);
        void Update(T entity);
        void Delete (T entity);
        void SaveChanges();
    }
}