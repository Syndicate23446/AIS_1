using Model;

namespace DataAccessLayer
{
    public class EntityUnitOfWorkCreate : IUnitOfWorkCreate
    {
        public IUnitOfWork Create()
        {
            return new EntityUnitOfWork();
        }
    }
}
