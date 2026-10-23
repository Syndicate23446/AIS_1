using System;
using System.Collections.Generic;
using Model;

namespace DataAccessLayer
{
    /// <summary>
    /// Определяет операции чтения и изменения объектов в хранилище.
    /// </summary>
    /// <typeparam name="T">
    /// Тип объекта, реализующий <see cref="IDomainObject"/> и имеющий открытый конструктор без параметров.
    /// </typeparam>
    public interface IRepository<T> : IRepositoryBase<T> where T: class, IDomainObject, new()
    {
        /// <summary>
        /// Добавляет объект в хранилище.
        /// </summary>
        /// <param name="entity">Добавляемый объект типа <typeparamref name="T"/>.</param>
        void Add(T entity);

        /// <summary>
        /// Удаляет объект по идентификатору.
        /// </summary>
        /// <param name="Id">Идентификатор удаляемого объекта типа <see cref="Guid"/>.</param>
        void Delete(Guid Id);

        /// <summary>
        /// Получает все объекты из хранилища.
        /// </summary>
        /// <returns>Коллекция объектов типа <typeparamref name="T"/>.</returns>
        IEnumerable<T> ReadAll();

        /// <summary>
        /// Находит объект по идентификатору.
        /// </summary>
        /// <param name="Id">Идентификатор искомого объекта типа <see cref="Guid"/>.</param>
        /// <returns>
        /// Найденный объект типа <typeparamref name="T"/> или <see langword="null"/>, если объект отсутствует.
        /// </returns>
        T ReadById(Guid Id);

        /// <summary>
        /// Обновляет данные существующего объекта.
        /// </summary>
        /// <param name="entity">
        /// Объект типа <typeparamref name="T"/> с идентификатором и новыми значениями.
        /// </param>
        void Update(T entity);
    }
}
