using Model;

namespace DataAccessLayer
{
    public class EntityUnitOfWork : IUnitOfWork
    {
        private readonly DataContext _context;

        public IRepositoryBase<Entity> Entities { get; private set; }

        public IRepositoryBase<GameState> GameStates { get; private set; }

        public EntityUnitOfWork()
        {
            _context = new DataContext();

            Entities = new EntityRepository<Entity>(_context);

            GameStates = new EntityRepository<GameState>(_context);
        }

        public void Save() 
        {
            _context.SaveChanges();
        }
        public void Dispose() 
        {
            _context.Dispose();
        }
    }
}
