using System.Data.Entity;
using Model;

namespace DataAccessLayer
{
    public class DBContext : DbContext
    {
        public DBContext() : base("name=GameDB") 
        {
            Database.SetInitializer(new CreateDatabaseIfNotExists<DBContext>());
        }

        public DbSet<Entity> Entities { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Entity>().HasKey(e => e.Id);
            modelBuilder.Entity<Entity>().Ignore(e => e.Yield);
            modelBuilder.Entity<Entity>().Property(e => e.BaseYield).IsRequired();
            base.OnModelCreating(modelBuilder);
        }
    }
}
