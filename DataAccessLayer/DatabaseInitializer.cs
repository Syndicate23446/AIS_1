namespace DataAccessLayer
{
    /// <summary>
    /// Выполняет начальную подготовку базы данных через Entity Framework.
    /// </summary>
    public static class DatabaseInitializer
    {
        /// <summary>
        /// Запускает инициализацию базы данных для <see cref="DataContext"/>,
        /// если она ещё не выполнялась в текущем процессе.
        /// </summary>
        public static void Initialize()
        {
            using (DataContext context = new DataContext())
            {
                context.Database.Initialize(false);
            }
        }
    }
}
