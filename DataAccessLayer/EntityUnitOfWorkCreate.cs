using Model;

namespace DataAccessLayer
{
    /// <summary>
    /// Создаёт объекты <see cref="EntityUnitOfWork"/> для работы через Entity Framework.
    /// </summary>
    public class EntityUnitOfWorkCreate : IUnitOfWorkCreate
    {
        /// <summary>
        /// Создаёт новую единицу работы с базой данных.
        /// </summary>
        /// <returns>
        /// Новый объект <see cref="EntityUnitOfWork"/> через интерфейс <see cref="IUnitOfWork"/>.
        /// </returns>
        public IUnitOfWork Create()
        {
            return new EntityUnitOfWork();
        }
    }
}
