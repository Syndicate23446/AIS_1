using Model;

namespace DataAccessLayer
{
    /// <summary>
    /// Объединяет репозитории юнитов и состояний игры в общем контексте Entity Framework.
    /// </summary>
    public class EntityUnitOfWork : IUnitOfWork
    {
        private readonly DataContext _context;

        /// <summary>
        /// Репозиторий юнитов каталога и игрока типа <see cref="Entity"/>.
        /// </summary>
        public IRepositoryBase<Entity> Entities { get; private set; }
        /// <summary>
        /// Репозиторий состояний игры типа <see cref="GameState"/>.
        /// </summary>
        public IRepositoryBase<GameState> GameStates { get; private set; }

        /// <summary>
        /// Создаёт контекст базы данных и связанные с ним репозитории.
        /// </summary>
        public EntityUnitOfWork()
        {
            _context = new DataContext();

            Entities = new EntityRepository<Entity>(_context);

            GameStates = new EntityRepository<GameState>(_context);
        }
        /// <summary>
        /// Сохраняет все изменения текущего контекста в базе данных.
        /// </summary>
        public void Save() 
        {
            _context.SaveChanges();
        }
        /// <summary>
        /// Освобождает ресурсы контекста базы данных.
        /// </summary>
        public void Dispose() 
        {
            _context.Dispose();
        }
    }
}
