using System.Data;
using System.Data.SqlClient;
using Model;

namespace DataAccessLayer
{
    public class DapperUnitOfWork : IUnitOfWork
    {
        private readonly IDbConnection _connection;
        private readonly IDbTransaction _transaction;

        public IRepositoryBase<Entity> Entities { get; private set; }
        public IRepositoryBase<GameState> GameStates { get; private set; }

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

        public void Save()
        {
            _transaction.Commit();
        }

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
