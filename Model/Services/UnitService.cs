using Model.Enums;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Model.Services
{
    internal class UnitService
    {
        private readonly IUnitOfWorkCreate<Entity, GameState> _unitOfWorkCreate;
        private readonly Random _rand = new Random();

        private readonly IUnitCatalog _unitCatalog;

        private const int RandomUnitBaseCost = 200;
        private const double RandomUnitCostGrowth = 1.5;
        private const int RandomUnitMaxCost = 1000000;

        private int _randomUnitCost = RandomUnitBaseCost;

        /// <summary>
        /// Конструктор сервиса юнитов с внедрением фабрики работы с БД (Dependency Injection).
        /// </summary>
        public UnitService(IUnitOfWorkCreate<Entity, GameState> unitOfWorkCreate, IUnitCatalog unitCatalog)
        {
            _unitOfWorkCreate = unitOfWorkCreate ?? throw new ArgumentNullException(nameof(unitOfWorkCreate));
            _unitCatalog = unitCatalog ?? throw new ArgumentNullException(nameof(unitCatalog));
        }

        /// <summary>
        /// Текущая стоимость генерации случайного юнита.
        /// </summary>
        public int RandomUnitCost
        {
            get => _randomUnitCost;
            set
            {
                if (value < RandomUnitBaseCost)
                {
                    _randomUnitCost = RandomUnitBaseCost;
                }
                else if (value > RandomUnitMaxCost)
                {
                    _randomUnitCost = RandomUnitMaxCost;
                }
                else
                {
                    _randomUnitCost = value;
                }
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private IUnitOfWork<Entity, GameState> CreateUnitOfWork()
        {
            return _unitOfWorkCreate.Create();
        }

        /// <summary>
        /// Сбрасывает стоимость генерации случайного юнита до базовой.
        /// </summary>
        public int ResetRandomUnitCost()
        {
            RandomUnitCost = RandomUnitBaseCost;
            return RandomUnitCost;
        }

        /// <summary>
        /// Возвращает суммарный базовый доход всех юнитов армии игрока.
        /// </summary>
        public int GetTotalYield()
        {
            return GetPlayerUnits().Sum(e => e.Yield);
        }

        /// <summary>
        /// Возвращает каталог юнитов, доступных для покупки.
        /// </summary>
        public IReadOnlyList<Entity> GetUnitCatalog()
        {
            return _unitCatalog.Units.ToList().AsReadOnly();
        }

        /// <summary>
        /// Возвращает список купленных игроком юнитов (только для чтения).
        /// </summary>
        public IReadOnlyList<Entity> GetPlayerUnits()
        {
            using (var unitOfWork = CreateUnitOfWork())
            {
                return ReadPlayerUnits(unitOfWork).AsReadOnly();
            }
        }
        /// <summary>
        /// Используется для получения списка юнитов игрока в рамках одной транзакции.
        /// </summary>
        /// <param name="unitOfWork">Реализация UnitOfWork</param>
        /// <returns>Список юнитов игрока</returns>
        private List<Entity> ReadPlayerUnits(IUnitOfWork<Entity, GameState> unitOfWork)
        {
            List<Entity> units = new List<Entity>();
            foreach (var entity in unitOfWork.Entities.ReadAll())
            {
                if (entity.IsPlayerUnit)
                {
                    units.Add(entity);
                }
            }
            return units;
        }

        /// <summary>
        /// Создаёт нового юнита и добавляет его в общий каталог магазина.
        /// </summary>
        public void AddUnitToCatalog(string name, Race race, Rank rank, int baseYield, int price)
        {
            Entity unit = new Entity(name, race, rank, baseYield, price)
            {
                IsPlayerUnit = false
            };

            using (var unitOfWork = CreateUnitOfWork())
            {
                unitOfWork.Entities.Add(unit);
                unitOfWork.Save();
            }

            _unitCatalog.AddUnit(unit);
        }
        /// <summary>
        /// Создаёт нового юнита и добавляет его в армию игрока.
        /// </summary>
        /// <param name="race">Раса юнита</param>
        /// <param name="playerGold">Золото игрока</param>
        /// <param name="prestigeLevel">Уровень престижа</param>
        /// <param name="newCost">Новая стоимость случайного юнита</param>
        /// <returns>Результат добавления случайного юнита</returns>
        public AddRandomResult TryAddRandomUnit(Race race, ref long playerGold, int prestigeLevel, out int newCost)
        {
            newCost = RandomUnitCost;

            if (playerGold < RandomUnitCost)
            {
                return AddRandomResult.NotEnoughGold;
            }

            if (!_unitCatalog.AddUnitRandomized(race))
            {
                return AddRandomResult.NoMoreUnits;
            }

            Entity unit = _unitCatalog.Units[_unitCatalog.Units.Count - 1];
            long newGold = playerGold - RandomUnitCost;
            int calculatedCost = Math.Min(RandomUnitMaxCost, (int)Math.Ceiling(RandomUnitCost * RandomUnitCostGrowth));

            try
            {
                using (var unitOfWork = CreateUnitOfWork())
                {
                    unitOfWork.Entities.Add(unit);
                    var state = unitOfWork.GameStates.ReadAll().SingleOrDefault();
                    if (state != null)
                    {
                        state.Gold = newGold;
                        state.PrestigeLevel = prestigeLevel;
                        state.RandomUnitCost = calculatedCost;
                        unitOfWork.GameStates.Update(state);
                    }

                    unitOfWork.Save();
                }
            }
            catch
            {
                _unitCatalog.RemoveUnit(unit.Id);
                throw;
            }

            playerGold = newGold;
            RandomUnitCost = calculatedCost;
            newCost = calculatedCost;

            return AddRandomResult.Success;
        }

        /// <summary>
        /// Возвращает юнитов каталога, цена которых не превышает текущее золото игрока.
        /// </summary>
        public List<Entity> GetAffordableUnits(long currentGold)
        {
            return _unitCatalog.Units
                .Where(u => u.Price <= currentGold)
                .ToList();
        }

        /// <summary>
        /// Возвращает юнитов каталога указанной расы.
        /// </summary>
        public List<Entity> GetUnitsByRace(Race race)
        {
            return _unitCatalog.Units
                .Where(u => u.Race == race)
                .ToList();
        }

        /// <summary>
        /// Удаляет юнита из армии игрока по идентификатору.
        /// </summary>
        public bool RemovePlayerUnit(Guid id)
        {
            using (var unitOfWork = CreateUnitOfWork())
            {
                Entity unit = unitOfWork.Entities.ReadById(id);

                if (unit == null || !unit.IsPlayerUnit)
                {
                    return false;
                }

                unitOfWork.Entities.Delete(id);
                unitOfWork.Save();
            }
            return true;
        }

        /// <summary>
        /// Удаляет юнита из каталога по идентификатору.
        /// </summary>
        public bool RemoveCatalogUnit(Guid id)
        {
            using (var unitOfWork = CreateUnitOfWork())
            {
                Entity unit = unitOfWork.Entities.ReadById(id);

                if (unit == null || unit.IsPlayerUnit)
                {
                    return false;
                }

                unitOfWork.Entities.Delete(id);
                unitOfWork.Save();
            }

            _unitCatalog.RemoveUnit(id);
            return true;
        }

        /// <summary>
        /// Проверяет по имени, куплен ли юнит.
        /// </summary>
        public bool IsUnitOwnedbyName(Entity unit)
        {
            foreach (var playerUnit in GetPlayerUnits())
            {
                if (playerUnit.Name == unit.Name)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Обновляет характеристики юнита в каталоге.
        /// </summary>
        public bool EditCatalogUnit(Guid id, int baseYield, int price)
        {
            using (var unitOfWork = CreateUnitOfWork())
            {
                Entity old = unitOfWork.Entities.ReadById(id);

                if (old == null || old.IsPlayerUnit)
                {
                    return false;
                }

                Entity updated = new Entity(old.Name, old.Race, old.Rank, baseYield, price)
                {
                    Id = old.Id,
                    Level = old.Level,
                    IsPlayerUnit = false
                };

                unitOfWork.Entities.Update(updated);
                unitOfWork.Save();

                _unitCatalog.UpdateUnit(updated);
            }
            return true;
        }

        public Dictionary<string, List<Entity>> GetPlayerUnitsByRace() =>
            GetPlayerUnits().GroupBy(u => u.Race.ToString()).ToDictionary(g => g.Key, g => g.ToList());

        public Dictionary<string, List<Entity>> GetPlayerUnitsByRank() =>
            GetPlayerUnits().GroupBy(u => u.Rank.ToString()).ToDictionary(g => g.Key, g => g.ToList());

        public Dictionary<string, List<Entity>> GetCatalogUnitsByRace() =>
            _unitCatalog.Units.GroupBy(u => u.Race.ToString()).ToDictionary(g => g.Key, g => g.ToList());

        public Dictionary<string, List<Entity>> GetCatalogUnitsByRank() =>
            _unitCatalog.Units.GroupBy(u => u.Rank.ToString()).ToDictionary(g => g.Key, g => g.ToList());

        internal int CheapestAvailableCost()
        {
            int cheapest = RandomUnitCost;
            IReadOnlyList<Entity> catalog = GetUnitCatalog();
            for (int i = 0; i < catalog.Count; i++)
            {
                int price = catalog[i].Price;
                if (price < cheapest)
                {
                    cheapest = price;
                }
            }
            return cheapest;
        }

        /// <summary>
        /// Выбирает случайного юнита и проводит проверку на повышение уровня.
        /// </summary>
        public bool TryRandomLevelUp()
        {
            using (var unitOfWork = CreateUnitOfWork())
            {
                List<Entity> units = ReadPlayerUnits(unitOfWork);
                if (units.Count == 0) return false;

                Entity unit = units[_rand.Next(units.Count)];
                if (unit.Level >= 99) return false;

                Race race = unit.Race;
                var field = race.GetType().GetField(race.ToString());
                if (field == null) return false;

                var tierAttr = (TierAttribute)Attribute.GetCustomAttribute(field, typeof(TierAttribute));
                if (tierAttr == null || tierAttr.Tier <= 0) return false;

                double successChance = 0.05 / tierAttr.Tier;

                if (_rand.NextDouble() < successChance)
                {
                    unit.Level++;
                    unitOfWork.Entities.Update(unit);
                    unitOfWork.Save();
                    return true;
                }
            }
            return false;
        }
    }
}