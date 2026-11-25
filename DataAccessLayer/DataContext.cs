using System.Data.Entity;
using Model;

namespace DataAccessLayer
{
    public class DataContext : DbContext
    {
        public DbSet<Entity> Entities { get; set; }
        public DbSet<GameState> GameStates { get; set; }

        public DataContext() : base (@"Data Source=(LocalDB)\MSSQLLocalDB;
                                     AttachDbFilename=D:\Files\Just Files\Работы по вузу\Архитектура\AIS_1\Database\Database1.mdf;Integrated Security=True")
        {}
    }
}
