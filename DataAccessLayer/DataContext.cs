using System.Data.Entity;
using Model;

namespace DataAccessLayer
{
    /// <summary>
    /// Предоставляет доступ к юнитам и состояниям игры через Entity Framework.
    /// </summary>
    public class DataContext : DbContext
    {
        /// <summary>
        /// Набор юнитов каталога и игрока, представленных объектами <see cref="Entity"/>.
        /// </summary>
        public DbSet<Entity> Entities { get; set; }
        /// <summary>
        /// Набор сохранённых состояний игры типа <see cref="GameState"/>.
        /// </summary>
        public DbSet<GameState> GameStates { get; set; }

        /// <summary>
        /// Создаёт контекст с заданной строкой подключения к базе данных.
        /// </summary>
        public DataContext() : base (@"Data Source=(LocalDB)\MSSQLLocalDB;
                                     AttachDbFilename=C:\Users\Crusia\Desktop\Лабы\AIS_1\Database\Database1.mdf;Integrated Security=True")
        {}
    }
}
