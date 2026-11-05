using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Services
{
    internal interface IUnitCatalog
    {
        IReadOnlyList<Entity> Units { get; }
        void AddUnit(Entity entity);
        bool AddUnitRandomized(Race race);
        bool UpdateUnit(Entity updated);
        void RemoveUnit(Guid id);
        Entity GetUnitById(Guid id);
        void Clear();
    }
}
