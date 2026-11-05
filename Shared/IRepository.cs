using System;
using System.Collections.Generic;

namespace Shared
{
    public interface IRepository<T> where T : class, IDomainObject, new()
    {
        void Add(T entity);

        void Delete(Guid Id);

        IEnumerable<T> ReadAll();

        T ReadById(Guid Id);

        void Update(T entity);
    }
}
