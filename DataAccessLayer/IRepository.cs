using System;
using System.Collections.Generic;
using Model;

namespace DataAccessLayer
{
    public interface IRepository<T> : IRepositoryBase<T> where T: class, IDomainObject, new()
    {
        void Add(T entity);

        void Delete(Guid Id);

        IEnumerable<T> ReadAll();

        T ReadById(Guid Id);

        void Update(T entity);
    }
}
