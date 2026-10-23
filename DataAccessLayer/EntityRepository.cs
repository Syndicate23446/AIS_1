using System;
using System.Collections.Generic;
using System.Linq;
using Model;

namespace DataAccessLayer
{
    /// <summary>
    /// Выполняет операции с объектами через Entity Framework.
    /// </summary>
    /// <typeparam name="T">
    /// Тип объекта, реализующий <see cref="IDomainObject"/> и имеющий открытый конструктор без параметров.
    /// </typeparam>
    public class EntityRepository<T> : IRepository<T> where T : class, IDomainObject, new()
    {
        private readonly DataContext _context;

        /// <summary>
        /// Создаёт репозиторий с переданным контекстом базы данных.
        /// </summary>
        /// <param name="context">Общий контекст базы данных типа <see cref="DataContext"/>.</param>
        public EntityRepository(DataContext context) 
        {
            this._context = context;
        }

        /// <summary>
        /// Регистрирует объект в контексте для добавления в базу данных.
        /// </summary>
        /// <param name="Entity">Добавляемый объект типа <typeparamref name="T"/>.</param>
        public void Add(T Entity) 
        {
            _context.Set<T>().Add(Entity);  
        }

        /// <summary>
        /// Помечает найденный объект для удаления из базы данных.
        /// Если объект отсутствует, ничего не делает.
        /// </summary>
        /// <param name="Id">Идентификатор удаляемого объекта типа <see cref="Guid"/>.</param>
        public void Delete(Guid Id) 
        {
            T entity = ReadById(Id);

            if (entity == null) return;

            _context.Set<T>().Remove(entity);
        }

        /// <summary>
        /// Получает все объекты указанного типа из базы данных.
        /// </summary>
        /// <returns>Коллекция объектов типа <typeparamref name="T"/>.</returns>
        public IEnumerable<T> ReadAll() 
        {
            return _context.Set<T>().ToList();
        }

        /// <summary>
        /// Находит объект по идентификатору в контексте или базе данных.
        /// </summary>
        /// <param name="Id">Идентификатор искомого объекта типа <see cref="Guid"/>.</param>
        /// <returns>
        /// Найденный объект типа <typeparamref name="T"/> или <see langword="null"/>, если объект отсутствует.
        /// </returns>
        public T ReadById(Guid Id) 
        {
            return _context.Set<T>().Find(Id);
        }

        /// <summary>
        /// Обновляет значения найденного объекта в контексте.
        /// Если объект отсутствует, ничего не делает.
        /// </summary>
        /// <param name="Entity">
        /// Объект типа <typeparamref name="T"/> с идентификатором и новыми значениями.
        /// </param>
        public void Update(T Entity)
        {
            T old = ReadById(Entity.Id);
            
            if (old == null) return;

            _context.Entry(old).CurrentValues.SetValues(Entity);
        }
    }
}
