using System;

namespace Model
{
    /// <summary>
    /// Определяет объект модели, имеющий уникальный идентификатор.
    /// </summary>
    public interface IDomainObject
    {
        /// <summary>
        /// Уникальный идентификатор объекта типа <see cref="Guid"/>.
        /// </summary>
        Guid Id { get; }
    }
}
