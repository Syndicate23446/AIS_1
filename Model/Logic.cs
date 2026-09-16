using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Logic
    {
        private Entity entity;
        public List<(string, Guid)> GetUnitCatalog()
        {
            List<(string, Guid)> catalog = new List<(string, Guid)>();
            foreach (var unit in UnitCatalog.Units)
            {
                catalog.Add((unit.Info(), unit.id));
            }
            return catalog;
        }
        public void AddEntityFromCatalog(Guid id)
        {
            entity = UnitCatalog.Units.FirstOrDefault(u => u.id == id)?.GetClone();
        }
        public void NewEntity(Entity entity)
        {
            this.entity = entity;
        }
        public void RemoveEntity(Guid id)
        {
            if (this.entity != null && this.entity.id == id)
            {
                this.entity = null;
            }
        }
        public void EditEntity(int index)
        {

        }
    }
}
