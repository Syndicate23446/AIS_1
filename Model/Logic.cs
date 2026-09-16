using System;
using System.Collections.Generic;
using System.Linq;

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
            return _playerUnits.AsReadOnly();
        }

        public void AddUnitToCatalog(string name, Race race, Rank rank, int health, int damage, int defense, int price) 
        {
            Entity newUnit = new Entity(name, race, rank, health, damage, defense, price);
            UnitCatalog.AddUnit(newUnit);
        }
        public List<Entity> GetAffordableUnits()
        {
            return UnitCatalog.Units
                .Where(u => u.Price <= _gold)
                .ToList();
        }
        public List<Entity> GetUnitsByRace(Race race)
        {
            return UnitCatalog.Units
                .Where(u => u.Race == race)
                .ToList();
        }
        public bool RemovePlayerUnit(Guid id)
        {
            var unit = _playerUnits.FirstOrDefault(e => e.id == id);
            if (unit != null)
            {
                _playerUnits.Remove(unit);
            }
            return false;
        }
        public bool BuyUnit(Guid unitId) 
        {
            Entity temp = UnitCatalog.GetUnitById(unitId);

            if ((temp == null) || (temp.Price > Gold)) { return false; }

            _gold -= temp.Price;
            _playerUnits.Add(temp.Clone());
            return true;
        }

        public bool SellPlayerUnit(Guid unitId)
        {
            Entity unit = _playerUnits.FirstOrDefault(a => a.id == unitId);
            if (unit != null) 
            {
                _playerUnits.Remove(unit);
                _gold += unit.Price/2;

                return true;
            }
            return false;
        }

        public bool EditCatalogUnit(Guid id, int health, int damage, int defense, int price)
        {
            var old = UnitCatalog.GetUnitById(id);
            if (old == null) return false;

            var updated = new Entity(old.Name, old.Race, old.Rank, health, damage, defense, price);
            updated.id = id;           

            return UnitCatalog.UpdateUnit(updated);
        }

        public Dictionary<Race, List<Entity>> GetPlayerUnitsByRace()
        {
            return _playerUnits.GroupBy(u => u.Race)
                               .ToDictionary(g => g.Key, g => g.ToList());
        }

        public Dictionary<Rank, List<Entity>> GetPlayerUnitsByRank()
        {
            return _playerUnits.GroupBy(u => u.Rank)
                               .ToDictionary(g => g.Key, g => g.ToList());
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
