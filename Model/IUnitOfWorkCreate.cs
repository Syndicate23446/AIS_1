namespace Model
{
    /// <summary>
    /// Определяет создание единиц работы без зависимости от конкретного способа доступа к данным.
    /// </summary>
    public interface IUnitOfWorkCreate
    {
        /// <summary>
        /// Создаёт новую единицу работы.
        /// </summary>
        /// <returns>Объект, реализующий <see cref="IUnitOfWork"/>.</returns>
        IUnitOfWork Create();
    }
}
