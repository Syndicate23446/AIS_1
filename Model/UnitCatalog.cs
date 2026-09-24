using System;
using System.Collections.Generic;
using System.Linq;

namespace Model
{
    internal static class UnitCatalog
    {
        private static List<Entity> _units { get; } = new List<Entity>()
        {
            new Entity("Скелет", Race.Нежить, Rank.Обычный, 10, 15) { },
            new Entity("Рыцарь", Race.Человек, Rank.Опытный, 20, 250) { },
            new Entity("Эльф-Гурман", Race.Эльф, Rank.Обычный, 15, 100) { },
            new Entity("Демон-Разрушитель", Race.Демон, Rank.Ветеран, 50, 1000) { },
            new Entity("Страж Врат", Race.Небожитель, Rank.Ветеран, 200, 10000) { }
        };
        /// <summary>
        /// Список всех юнитов каталога, доступный только для чтения.
        /// Изменять каталог можно только через <see cref="AddUnit"/> и <see cref="UpdateUnit"/>.
        /// </summary>
        public static IReadOnlyList<Entity> Units => _units.AsReadOnly();
        /// <summary>Добавляет нового юнита в каталог магазина.</summary>
        /// <param name="entity">Сущность <see cref="Entity"/></param>
        public static void AddUnit(Entity entity) 
        {
            _units.Add(entity);
        }
        public static void RemoveUnit(Guid id)
        {
            var unit = GetUnitById(id);
            if (unit != null)
            {
                _units.Remove(unit);
            }
        }
        /// <summary>
        /// Возвращает юнита по идентификатору.
        /// Если юнита с таким id нет — возвращает null.
        /// </summary>
        /// <param name="id">ID юнита</param>
        /// <returns>Сущность Entity</returns>
        public static Entity GetUnitById(Guid id) 
        {
            return _units.FirstOrDefault(g => g.id == id);
        }
        /// <summary>
        /// Заменяет существующего юнита (по совпадению id) на обновлённого.
        /// </summary>
        /// <param name="updated">Юнит, по данным которого произойдёт обновление</param>
        /// <returns>true, если юнит найден и обновлён; иначе false.</returns>
        public static bool UpdateUnit(Entity updated)
        {
            int index = _units.FindIndex(u => u.id == updated.id);
            if (index == -1) return false;
            _units[index] = updated;
            return true;
        }
    };   
}
