using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Logic
    {
        public event Action StateChanged;
        public void SubscribeToStateChanged(params Action[] handlers)
        {
            for (int i = 0; i < handlers.Length; i++)
            {
                StateChanged += handlers[i];
            }
        }
        private List<Entity> _playerunits = new List<Entity>();
        private int _gold = 500;
        public int Gold 
        { 
            set { _gold = value; }      
            get { return _gold; }
        }

        public IReadOnlyList<Entity> GetUnitCatalog() 
        {
            return UnitCatalog.Units;
        }

        public IReadOnlyList<Entity> GetPlayerUnits() 
        {
            return _playerunits.AsReadOnly();
        }

        public void AddUnitToCatalog(string name, Race race, Rank rank, int health, int damage, int defense, int price) 
        {
            Entity newUnit = new Entity(name, race, rank, health, damage, defense, price);
            UnitCatalog.AddUnit(newUnit);
        }

        public bool BuyUnit(Guid unitId) 
        {
            Entity temp = UnitCatalog.GetUnitById(unitId);

            if ((temp == null) || (temp.Price > Gold)) { return false; }

            _gold -= temp.Price;
            _playerunits.Add(temp.Clone());
            return true;
        }

        public bool SellPlayerUnit(Guid unitId)
        {
            Entity unit = _playerunits.FirstOrDefault(a => a.id == unitId);
            if (unit != null) 
            {
                _playerunits.Remove(unit);
                _gold += unit.Price;

                return true;
            }
            return false;
        }

        public Dictionary<Race, List<Entity>> GetPlayerUnitsByRace() 
        {
            return _playerunits.GroupBy(u => u.Race).ToDictionary(a => a.Key , a => a.ToList());
        }

        public Dictionary<Race, List<Entity>> GetCatalogUnitsByRace()
        {
            return UnitCatalog.Units.GroupBy(u => u.Race).ToDictionary(a => a.Key, a => a.ToList());
        }



        //public List<(string, Guid)> GetUnitCatalog()
        //{
        //    List<(string, Guid)> catalog = new List<(string, Guid)>();
        //    foreach (var unit in UnitCatalog.Units)
        //    {
        //        catalog.Add((unit.Info(), unit.id));
        //    }
        //    return catalog;
        //}
        //public void AddEntityFromCatalog(Guid id)
        //{
        //    entity = UnitCatalog.Units.FirstOrDefault(u => u.id == id)?.GetClone();
        //}
        //public void NewEntity(Entity entity)
        //{
        //    this.entity = entity;
        //}
        //public void RemoveEntity(Guid id)
        //{
        //    if (this.entity != null && this.entity.id == id)
        //    {
        //        this.entity = null;
        //    }
        //}
        //public void EditEntity(int index)
        //{

        //}
    }
}
