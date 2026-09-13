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
        
        public void AddEntityFromCatalog()
        {
            
        }
        public s GetUnitCatalog()
        public void AddEntity(Entity entity)
        {
            _entites.Add(entity);
        }
        public void RemoveEntity(Guid id)
        {
            _entites.RemoveAll(e => e.id == id);
        }
    }
}
