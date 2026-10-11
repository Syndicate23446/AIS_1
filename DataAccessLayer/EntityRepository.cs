using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Model;

namespace DataAccessLayer
{
    public class EntityRepository<T> : IRepository<T> where T : class, IDomainObject, new() 
    {
        private readonly DBContext _context = new DBContext();

        public T ReadById(Guid Id) 
        {
            return _context.Set<T>().Find(Id);
        }

        public void Add(T entity) 
        {
            _context.Set<T>().Add(entity);
            _context.SaveChanges();
        }

        public void Delete(Guid Id)
        {
            var entity = ReadById(Id);
            if (entity != null) 
            {
                _context.Set<T>().Remove(entity);
                _context.SaveChanges();
            }
        }

        public IEnumerable<T> ReadAll() 
        {
            return _context.Set<T>().ToList();
        }

        public void Update(T entity) 
        {
            _context.Entry(entity).State = EntityState.Modified;
            _context.SaveChanges();
        }
    }
}