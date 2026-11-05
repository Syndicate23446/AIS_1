namespace Shared
{
    public interface IUnitOfWorkCreate<TEntity, TGameState> where TEntity : class, IDomainObject, new() where TGameState : class, IDomainObject, new()
    {
        IUnitOfWork<TEntity, TGameState> Create();
    }
}
