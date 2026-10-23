using System;

namespace Model
{
    /// <summary>
    /// Предоставляет репозитории юнитов и состояний игры
    /// с общим сохранением изменений и освобождением ресурсов.
    /// </summary>
    public interface IUnitOfWork : IDisposable 
                                                               
    {
        /// <summary>
        /// Репозиторий юнитов каталога и игрока типа <see cref="Entity"/>.
        /// </summary>
        IRepositoryBase<Entity> Entities { get; }

        /// <summary>
        /// Репозиторий состояний игры типа <see cref="GameState"/>.
        /// </summary>
        IRepositoryBase<GameState> GameStates { get; }

        /// <summary>
        /// Сохраняет изменения, выполненные через репозитории текущей единицы работы.
        /// </summary>
        void Save();
    }

}
