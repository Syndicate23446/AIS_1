using AIS_1;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public enum AddRandomResult
    {
        Success,
        NotEnoughGold,
        NoMoreUnits
    }

    public class Logic : IDisposable
    {
        public readonly GameTimer TickTimer;
        private readonly TimeSpan _baseInterval = TimeSpan.FromSeconds(4);
        private bool _isDisposed;
        public event Action GameOver;
        private bool _gameOver;
        private int _gold = 500;
        public int GoldPerTick { get; private set; }
        /// <summary>
        /// Текущее количество золота игрока
        /// </summary>
        public int Gold
        {
            get { return _gold; }
            set 
            { 
                _gold = value;
                GoldChanged?.Invoke();
                CheckGameOver();
            }
        }

        private const int RandomUnitBaseCost = 200;
        private const double RandomUnitCostGrowth = 1.5;
        private const int RandomUnitMaxCost = 1000000;

        public int RandomUnitCost { get; private set; } = RandomUnitBaseCost;

        public int PrestigeLevel { get; private set; } = 0;
        private const int MaxPrestigeLevel = 3;
        private static readonly int[] PrestigeMultipliers = { 1, 3, 10, 30 };
        private static readonly int[] PrestigeIncomeRequirements = { 20000, 60000, 180000 };
        public int IncomeMultiplier => PrestigeMultipliers[PrestigeLevel];

        public Logic()
        {
            

            UnitCatalog.AddUnitRandomized(Race.Человек);
            UnitCatalog.AddUnitRandomized(Race.Нежить);
            UnitCatalog.AddUnitRandomized(Race.Эльф);
            UnitCatalog.AddUnitRandomized(Race.Небожитель);
            UnitCatalog.AddUnitRandomized(Race.Демон);

            _isDisposed = false;
            TickTimer = new GameTimer(_baseInterval);
            SubsribeToTick(GoldTickAdd);
            SubscribeToStateChanged(CalculateTotalYield);
            TickTimer.Start();
            CalculateTotalYield();
        }
        protected event Action StateChanged;
        protected event Action GoldChanged;
        protected event Action PlayerUnitsChanged;
        public void SubscribeToStateChanged(params Action[] handlers)
        {
            for (int i = 0; i < handlers.Length; i++)
            {
                StateChanged += handlers[i];
            }
        }
        public void SubscribeToGoldChanged(params Action[] handlers)
        {
            for (int i = 0; i < handlers.Length; i++)
            {
                GoldChanged += handlers[i];
            }
        }
        public void SubsribeToTick(params Action[] handlers)
        {
            for (int i = 0; i < handlers.Length; i++)
            {
                TickTimer.OnTick += handlers[i];
            }
        }
        private List<Entity> PlayerUnits = new List<Entity>();
        /// <summary>
        /// Подсчет общей доходности юнитов
        /// </summary>
        public void CalculateTotalYield()
        {
            int totalYield = 0;

            foreach (var unit in PlayerUnits)
            {
                int impact = unit.Yield;
                totalYield += impact;
            }

            GoldPerTick = (int)(totalYield * IncomeMultiplier);
            CheckGameOver();
        }
        /// <summary>
        /// Начисление монет за тик
        /// </summary>
        public void GoldTickAdd()
        {
            Gold += Math.Max(0, GoldPerTick);
        }
        /// <summary>
        /// Возвращает каталог юнитов, доступных для покупки.
        /// </summary>
        /// <returns>Список</returns>
        public IReadOnlyList<Entity> GetUnitCatalog() 
        {
            return UnitCatalog.Units;
        }
        /// <summary>
        /// Возвращает список купленных игроком юнитов (только для чтения).
        /// </summary>
        /// <returns>Список</returns>
        public IReadOnlyList<Entity> GetPlayerUnits() 
        {
            return PlayerUnits.AsReadOnly();
        }
        /// <summary>
        /// Создаёт нового юнита и добавляет его в общий каталог магазина.
        /// </summary>
        /// <param name="name">Имя юнита</param>
        /// <param name="race">Раса юнита</param>
        /// <param name="rank">Ранг юнита</param>
        /// <param name="baseYield">Базовый доход юнита</param>
        /// <param name="price">Цена юнита</param>
        public void AddUnitToCatalog(string name, Race race, Rank rank, int baseYield, int price) 
        {
            Entity newUnit = new Entity(name, race, rank, baseYield, price);
            UnitCatalog.AddUnit(newUnit);

            StateChanged?.Invoke();
        }
        /// <summary>
        /// Создаёт рандомного юнита по расе и добавляет его в общий каталог магазина.
        /// </summary>
        /// <param name="race">Раса юнита</param>
        public AddRandomResult AddRandomUnitToCatalog(Race race)
        {
            if (Gold < RandomUnitCost)
                return AddRandomResult.NotEnoughGold;

            if (!UnitCatalog.AddUnitRandomized(race))
                return AddRandomResult.NoMoreUnits;

            Gold -= RandomUnitCost;
            RandomUnitCost = Math.Min(RandomUnitMaxCost, (int)Math.Ceiling(RandomUnitCost * RandomUnitCostGrowth));

            StateChanged?.Invoke();
            return AddRandomResult.Success;
        }
        /// <summary>
        /// Возвращает юнитов каталога, цена которых не превышает текущее золото игрока.
        /// </summary>
        /// <returns>Список</returns>
        public List<Entity> GetAffordableUnits()
        {
            return UnitCatalog.Units
                .Where(u => u.Price <= _gold)
                .ToList();
        }
        /// <summary>
        /// Возвращает юнитов каталога указанной расы.
        /// </summary>
        /// <param name="race">Раса юнитов</param>
        /// <returns>Список</returns>
        public List<Entity> GetUnitsByRace(Race race)
        {
            return UnitCatalog.Units
                .Where(u => u.Race == race)
                .ToList();
        }
        /// <summary>
        /// Удаляет юнита из армии игрока по идентификатору, без возврата золота.
        /// </summary>
        /// <param name="id">ID юнита</param>
        /// <returns>true, если юнит найден и удалён; иначе false.</returns>
        public bool RemovePlayerUnit(Guid id)
        {
            var unit = PlayerUnits.FirstOrDefault(e => e.id == id);
            if (unit != null)
            {
                StateChanged?.Invoke();
                PlayerUnits.Remove(unit);
            }
            return false;
        }
        /// <summary>
        /// Удаляет юнита из каталога по идентификатору.
        /// </summary>
        /// <param name="id">ID юнита</param>
        /// <returns>true, если юнит найден и удалён; иначе false.</returns>
        public bool RemoveCatalogUnit(Guid id)
        {
            StateChanged?.Invoke();
            UnitCatalog.RemoveUnit(id);
            return true;
        }

        /// <summary>
        /// Покупает юнита из каталога: списывает цену из золота и добавляет копию в армию.
        /// </summary>
        /// <param name="unitId">ID юнита</param>
        /// <returns>false, если юнита нет в каталоге или не хватает золота.</returns>
        public bool BuyUnit(Guid unitId) 
        {
            Entity temp = UnitCatalog.GetUnitById(unitId);

            if ((temp == null) || (temp.Price > Gold)) { return false; }

            Gold -= temp.Price;
            PlayerUnits.Add(temp.Clone());

            StateChanged?.Invoke();
            return true;
        }
        /// <summary>
        /// Продаёт юнита из армии: удаляет его и возвращает половину цены в золото.
        /// </summary>
        /// <param name="unitId">ID юнита</param>
        /// <returns>false, если юнит с таким id не найден.</returns>
        public bool SellPlayerUnit(Guid unitId)
        {
            Entity unit = PlayerUnits.FirstOrDefault(a => a.id == unitId);
            if (unit != null) 
            {
                PlayerUnits.Remove(unit);
                Gold += unit.Price/2;

                StateChanged?.Invoke();
                return true;
            }
            return false;
        }
        /// <summary>
        /// Обновляет характеристики юнита в каталоге.
        /// Меняются только здоровье, урон, защита и цена; имя, раса, ранг и id сохраняются.
        /// </summary>
        /// <param name="id">ID юнита</param>
        /// <param name="baseYield">Базовый доход юнита</param>
        /// <param name="price">Цена юнита</param>
        /// <returns>false, если юнит с таким id не найден.</returns>
        public bool EditCatalogUnit(Guid id, int baseYield, int price)
        {
            var old = UnitCatalog.GetUnitById(id);
            if (old == null) return false;

            var updated = new Entity(old.Name, old.Race, old.Rank, baseYield, price);
            updated.id = id;

            StateChanged?.Invoke();

            return UnitCatalog.UpdateUnit(updated);
        }
        /// <summary>Группирует армию игрока по расе.</summary>
        /// <returns>Словарь с ключом по расе</returns>
        public Dictionary<Race, List<Entity>> GetPlayerUnitsByRace()
        {
            return PlayerUnits.GroupBy(u => u.Race)
                               .ToDictionary(g => g.Key, g => g.ToList());
        }
        /// <summary>Группирует армию игрока по рангу.</summary>
        /// <returns>Словарь с ключом по расе</returns>
        public Dictionary<Rank, List<Entity>> GetPlayerUnitsByRank()
        {
            return PlayerUnits.GroupBy(u => u.Rank)
                               .ToDictionary(g => g.Key, g => g.ToList());
        }
        private void CheckGameOver()
        {
            if (_gameOver) return;
            if (Gold <= 0 && GoldPerTick <= 0)
            {
                _gameOver = true;
                GameOver?.Invoke();
            }
        }

        public void Prestige() 
        {
            if (!CanPrestige) return;

            PrestigeLevel++;

            PlayerUnits.Clear();
            CalculateTotalYield();
            Gold = 500;

            StateChanged?.Invoke();
        }

        public int PrestigeIncomeRequirement 
        {
            get 
            {
                if (PrestigeLevel < PrestigeIncomeRequirements.Length) 
                    {
                        return PrestigeIncomeRequirements[PrestigeLevel];
                    }
                return int.MaxValue;
            }
        }

        public bool CanPrestige 
        {
            get 
            {
                if (PrestigeLevel >= MaxPrestigeLevel) 
                {
                    return false;
                }
                if (GoldPerTick < PrestigeIncomeRequirement) 
                {
                    return false;
                }
                return true;
            }
        }
        public bool IsMaxPrestige
        {
            get
            {
                if (PrestigeLevel >= MaxPrestigeLevel)
                {
                    return true;
                }
                return false;
            }
        }

        public void Dispose()
        {
            if (_isDisposed) return;
            TickTimer.Dispose();

            _isDisposed = true;
        }
    }
}
