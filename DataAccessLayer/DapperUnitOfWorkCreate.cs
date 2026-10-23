using Model;

namespace DataAccessLayer
{
    /// <summary>
    /// Создаёт объекты <see cref="DapperUnitOfWork"/> с заданной строкой подключения.
    /// </summary>
    public class DapperUnitOfWorkCreate : IUnitOfWorkCreate
    {
        private readonly string connectionString;

        /// <summary>
        /// Сохраняет строку подключения для создания единиц работы.
        /// </summary>
        /// <param name="connectionString">
        /// Строка подключения к базе данных типа <see cref="System.String"/>.
        /// </param>
        public DapperUnitOfWorkCreate(string connectionString)
        {
            this.connectionString = connectionString;
        }

        /// <summary>
        /// Создаёт новую единицу работы с отдельным соединением и транзакцией.
        /// </summary>
        /// <returns>
        /// Новый объект <see cref="DapperUnitOfWork"/> через интерфейс <see cref="IUnitOfWork"/>.
        /// </returns>
        public IUnitOfWork Create()
        {
            return new DapperUnitOfWork(connectionString);
        }
    }
}
