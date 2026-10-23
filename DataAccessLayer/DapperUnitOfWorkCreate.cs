using Model;

namespace DataAccessLayer
{
    public class DapperUnitOfWorkCreate : IUnitOfWorkCreate
    {
        private readonly string connectionString;

        public DapperUnitOfWorkCreate(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public IUnitOfWork Create()
        {
            return new DapperUnitOfWork(connectionString);
        }
    }
}
