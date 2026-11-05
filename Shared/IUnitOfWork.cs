using System;

namespace Shared
{
    public interface IUnitOfWork<TEntity, TGameState> : IDisposable where TEntity : class, IDomainObject, new() where TGameState : class, IDomainObject, new()
    {
        IRepository<TEntity> Entities { get; }

        IRepository<TGameState> GameStates { get; }

        void Save();
    }

}
