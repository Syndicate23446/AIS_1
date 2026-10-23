using System;
using System.Collections.Generic;
using System.Linq;
using Model;

namespace DataAccessLayer
{
    public class EntityRepository<T> : IRepository<T> where T : class, IDomainObject, new()
    {
        private readonly DataContext _context;

        public EntityRepository(DataContext context) 
        {
            this._context = context;
        }

        public void Add(T Entity) 
        {
            _context.Set<T>().Add(Entity);  
        }

        public void Delete(Guid Id) 
        {
            T entity = ReadById(Id);

            if (entity == null) return;

            _context.Set<T>().Remove(entity);
        }

        public IEnumerable<T> ReadAll() 
        {
            return _context.Set<T>().ToList();
        }

        public T ReadById(Guid Id) 
        {
            return _context.Set<T>().Find(Id);
        }

        public void Update(T Entity)
        {
            T old = ReadById(Entity.Id);
            
            if (old == null) return;

            _context.Entry(old).CurrentValues.SetValues(Entity);
        }
    }
}
