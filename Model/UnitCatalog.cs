using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    internal static class UnitCatalog
    {
        public static IReadOnlyList<Entity> Units { get; } = new List<Entity>()
        {
            new Entity("Скелет", Race.Нежить, Rank.Обычный, 100, 20, 10) { },
            new Entity("Рыцарь", Race.Человек, Rank.Опытный, 100, 30, 5) { }
        };
    }
}
