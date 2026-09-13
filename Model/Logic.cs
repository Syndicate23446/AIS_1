using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Logic
    {
        private List<Entity> _entites = new List<Entity>{ };
        
        public List<string> GetUnitCatalog()
        {
            List<string> catalog = new List<string>();
            foreach (var unit in UnitCatalog.Units)
            {
                catalog.Add(unit.Info());
            }
            return catalog;
        }
        public void AddEntityFromCatalog(int index)
        {
            if (index >= 0 && index < UnitCatalog.Units.Count)
            {
                _entites.Add(UnitCatalog.Units[index].GetClone());
            }
        }
        public void AddEntity(Entity entity)
        {
            _entites.Add(entity);
        }
        public void RemoveEntity(Guid id)
        {
            _entites.RemoveAll(e => e.id == id);
        }
        public List<string> 
    }
}
