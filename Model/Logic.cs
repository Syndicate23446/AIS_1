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
        private List<Entity> _playerUnits = new List<Entity>();
        private int _gold = 500;
        /// <summary>Текущее количество золота игрока.</summary>
        public int Gold 
        { 
            set { _gold = value; }      
            get { return _gold; }
        }
        /// <summary>
        ///         /// <summary>Возвращает каталог юнитов, доступных для покупки.</summary>

        /// </summary>
        /// <returns>вфыввыффыв</returns>
        public IReadOnlyList<Entity> GetUnitCatalog() 
        {
            return UnitCatalog.Units;
        }
        /// <summary>Возвращает список купленных игроком юнитов (только для чтения).</summary>
        public IReadOnlyList<Entity> GetPlayerUnits() 
        {
            return _playerUnits.AsReadOnly();
        }
        /// <summary>
        /// Создаёт нового юнита и добавляет его в общий каталог магазина.
        /// </summary>
        public void AddUnitToCatalog(string name, Race race, Rank rank, int health, int damage, int defense, int price) 
        {
            Entity newUnit = new Entity(name, race, rank, health, damage, defense, price);
            UnitCatalog.AddUnit(newUnit);

            StateChanged?.Invoke();
        }
        /// <summary>
        /// Возвращает юнитов каталога, цена которых не превышает текущее золото игрока.
        /// </summary>
        public List<Entity> GetAffordableUnits()
        {
            return UnitCatalog.Units
                .Where(u => u.Price <= _gold)
                .ToList();
        }
        /// <summary>Возвращает юнитов каталога указанной расы.</summary>
        public List<Entity> GetUnitsByRace(Race race)
        {
            return UnitCatalog.Units
                .Where(u => u.Race == race)
                .ToList();
        }
        /// <summary>
        /// Удаляет юнита из армии игрока по идентификатору, без возврата золота.
        /// </summary>
        /// <returns>true, если юнит найден и удалён; иначе false.</returns>
        public bool RemovePlayerUnit(Guid id)
        {
            var unit = _playerUnits.FirstOrDefault(e => e.id == id);
            if (unit != null)
            {
                StateChanged?.Invoke();
                _playerUnits.Remove(unit);
            }
            return false;
        }

        public bool RemoveCatalogUnit(Guid id)
        {
            StateChanged?.Invoke();
            UnitCatalog.RemoveUnit(id);
            return true;
        }

        /// <summary>
        /// Покупает юнита из каталога: списывает цену из золота и добавляет копию в армию.
        /// </summary>
        /// <returns>false, если юнита нет в каталоге или не хватает золота.</returns>
        public bool BuyUnit(Guid unitId) 
        {
            Entity temp = UnitCatalog.GetUnitById(unitId);

            if ((temp == null) || (temp.Price > Gold)) { return false; }

            _gold -= temp.Price;
            _playerUnits.Add(temp.Clone());

            StateChanged?.Invoke();
            return true;
        }
        /// <summary>
        /// Продаёт юнита из армии: удаляет его и возвращает половину цены в золото.
        /// </summary>
        /// <returns>false, если юнит с таким id не найден.</returns>
        public bool SellPlayerUnit(Guid unitId)
        {
            Entity unit = _playerUnits.FirstOrDefault(a => a.id == unitId);
            if (unit != null) 
            {
                _playerUnits.Remove(unit);
                _gold += unit.Price/2;

                StateChanged?.Invoke();
                return true;
            }
            return false;
        }
        /// <summary>
        /// Обновляет характеристики юнита в каталоге.
        /// Меняются только здоровье, урон, защита и цена; имя, раса, ранг и id сохраняются.
        /// </summary>
        /// <returns>false, если юнит с таким id не найден.</returns>
        public bool EditCatalogUnit(Guid id, int health, int damage, int defense, int price)
        {
            var old = UnitCatalog.GetUnitById(id);
            if (old == null) return false;

            var updated = new Entity(old.Name, old.Race, old.Rank, health, damage, defense, price);
            updated.id = id;

            StateChanged?.Invoke();

            return UnitCatalog.UpdateUnit(updated);
        }
        /// <summary>Группирует армию игрока по расе.</summary>
        public Dictionary<Race, List<Entity>> GetPlayerUnitsByRace()
        {
            return _playerUnits.GroupBy(u => u.Race)
                               .ToDictionary(g => g.Key, g => g.ToList());
        }
        /// <summary>Группирует армию игрока по рангу.</summary>
        public Dictionary<Rank, List<Entity>> GetPlayerUnitsByRank()
        {
            return _playerUnits.GroupBy(u => u.Rank)
                               .ToDictionary(g => g.Key, g => g.ToList());
        }
    }
}
