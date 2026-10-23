using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Model
{
    /// <summary>
    /// Хранит каталог юнитов в памяти и создаёт случайных юнитов.
    /// </summary>
    internal static class UnitCatalog
    {
        private static List<Entity> _units { get; } = new List<Entity>() { };
        /// <summary>
        /// Список всех юнитов каталога, доступный только для чтения.
        /// Изменять каталог можно только через <see cref="AddUnit"/> и <see cref="UpdateUnit"/>.
        /// </summary>
        public static IReadOnlyList<Entity> Units => _units.AsReadOnly();
        /// <summary>
        /// Добавляет юнита в каталог в памяти.
        /// </summary>
        /// <param name="entity">Добавляемый юнит типа <see cref="Entity"/>.</param>
        public static void AddUnit(Entity entity) 
        {
            _units.Add(entity);
        }
        /// <summary>
        /// Удаляет всех юнитов из каталога в памяти.
        /// </summary>
        public static void Clear()
        {
            _units.Clear();
        }
        private static Random rand = new Random();
        private static List<string> _nameSuffixes = new List<string>()
        {
            "маг", "паладин", "чернокнижник", "бард", "кучер", "лучник", "шут", "некромант", "герой", "изгой"
        };
        /// <summary>
        /// Создаёт юнита заданной расы со случайными характеристиками
        /// и именем, отсутствующим в текущем каталоге.
        /// </summary>
        /// <param name="race">Раса создаваемого юнита из перечисления <see cref="Race"/>.</param>
        /// <returns>
        /// <see langword="true"/>, если юнит создан и добавлен;
        /// <see langword="false"/>, если раса не поддерживается или доступных имён нет.
        /// </returns>
        public static bool AddUnitRandomized(Race race)
        {
            Rank[] ranks = (Rank[])Enum.GetValues(typeof(Rank));
            Rank rank = ranks[rand.Next(0, ranks.Length)];
            int baseYield, price;
            string name;
            switch(race)
            {
                case Race.Человек:
                    baseYield = rand.Next(15, 30);
                    price = rand.Next(200, 450);
                    break;

                case Race.Нежить:
                    baseYield = rand.Next(35, 75);
                    price = rand.Next(600, 1200);
                    break;

                case Race.Эльф:
                    baseYield = rand.Next(80, 160);
                    price = rand.Next(2000, 3800);
                    break;

                case Race.Небожитель:
                    baseYield = rand.Next(200, 400);
                    price = rand.Next(8000, 14000);
                    break;

                case Race.Демон:
                    baseYield = rand.Next(500, 900);
                    price = rand.Next(25000, 35000);
                    break;

                default:
                    return false;
            }
            var field = race.GetType().GetField(race.ToString());
            if (field == null) return false;

            var attribute = (NameListAttribute)Attribute.GetCustomAttribute(field, typeof(NameListAttribute));
            if (attribute == null || attribute.Names == null || attribute.Names.Length == 0) return false;

            var existingNames = new HashSet<string>(_units.Select(u => u.Name));

            var candidates = new List<string>();
            foreach (var baseName in attribute.Names)
                foreach (var suffix in _nameSuffixes)
                {
                    string candidate = baseName + "-" + suffix;
                    if (!existingNames.Contains(candidate))
                        candidates.Add(candidate);
                }

            if (candidates.Count == 0) return false;

            name = candidates[rand.Next(candidates.Count)];
            _units.Add(new Entity(name, race, rank, baseYield, price));
            return true;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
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
            return _units.FirstOrDefault(g => g.Id == id);
        }
        /// <summary>
        /// Заменяет существующего юнита (по совпадению id) на обновлённого.
        /// </summary>
        /// <param name="updated">Юнит, по данным которого произойдёт обновление</param>
        /// <returns>true, если юнит найден и обновлён; иначе false.</returns>
        public static bool UpdateUnit(Entity updated)
        {
            int index = _units.FindIndex(u => u.Id == updated.Id);
            if (index == -1) return false;
            _units[index] = updated;
            return true;
        }
    };   
}
