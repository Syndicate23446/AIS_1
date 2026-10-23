using System;

namespace Model
{
    public interface IUnitOfWork : IDisposable 
                                                               
    {
        IRepositoryBase<Entity> Entities { get; }

        IRepositoryBase<GameState> GameStates { get; }

        void Save();
    }

}
