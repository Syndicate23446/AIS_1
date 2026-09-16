using System;
using System.Collections.Generic;
using System.Linq;

namespace Model
{
    internal static class UnitCatalog
    {
        private static List<Entity> _units { get; } = new List<Entity>()
        {
            new Entity("Скелет", Race.Нежить, Rank.Обычный, 100, 20, 10, 15) { },
            new Entity("Рыцарь", Race.Человек, Rank.Опытный, 100, 30, 5, 50) { }
        };

        public static IReadOnlyList<Entity> Units => _units.AsReadOnly();

        public static void AddUnit(Entity entity) 
        {
            _units.Add(entity);
        }

        public static Entity GetUnitById(Guid id) 
        {
            return _units.FirstOrDefault(g => g.id == id);
        }
        public static bool UpdateUnit(Entity updated)
        {
            int index = _units.FindIndex(u => u.id == updated.id);
            if (index == -1) return false;
            _units[index] = updated;
            return true;
        }
    };
        
}
