using System.Data;
using System.Data.SqlClient;
using Model;

namespace DataAccessLayer
{
    /// <summary>
    /// Объединяет репозитории Dapper в рамках одного соединения и общей транзакции.
    /// </summary>
    public class DapperUnitOfWork : IUnitOfWork
    {
        private readonly IDbConnection _connection;
        private readonly IDbTransaction _transaction;

        /// <summary>
        /// Репозиторий юнитов каталога и игрока типа <see cref="Entity"/>.
        /// </summary>
        public IRepositoryBase<Entity> Entities { get; private set; }
        /// <summary>
        /// Репозиторий состояний игры типа <see cref="GameState"/>.
        /// </summary>
        public IRepositoryBase<GameState> GameStates { get; private set; }

        /// <summary>
        /// Открывает соединение с базой данных, начинает транзакцию и создаёт репозитории.
        /// </summary>
        /// <param name="connectionString">
        /// Строка подключения к базе данных типа <see cref="System.String"/>.
        /// </param>
        public DapperUnitOfWork(string connectionString) 
        {
            _connection = new SqlConnection(connectionString);

            try 
            {
                _connection.Open();
                _transaction = _connection.BeginTransaction();

                Entities = new DapperEntityRepository(_connection, _transaction);
                GameStates = new DapperGameStateRepository(_connection, _transaction);
            }
            catch 
            {
                _connection.Dispose();
                throw;
            }
        }

        /// <summary>
        /// Подтверждает текущую транзакцию и сохраняет выполненные изменения.
        /// </summary>
        public void Save()
        {
            _transaction.Commit();
        }

        /// <summary>
        /// Освобождает транзакцию и соединение с базой данных.
        /// Неподтверждённые изменения откатываются.
        /// </summary>
        public void Dispose()
        {
            try
            {
                _transaction.Dispose();
            }
            finally
            {
                _connection.Dispose();
            }
        }
    }
}
