using System;
using System.Collections.Generic;
using System.Linq;

namespace Model
{
    /// <summary>
    /// Результат добавления случайного юнита в каталог.
    /// </summary>
    public enum AddRandomResult
    {
        Success,
        NotEnoughGold,
        NoMoreUnits,
        
    }
    /// <summary>
    /// Результат покупки юнита из каталога.
    /// </summary>
    public enum BuyResult 
    {
        Success,
        NotEnoughGold,
        AlreadyOwned,
        NotFound
    }
    /// <summary>
    /// Возможный результат завершения игры.
    /// </summary>
    public enum GameOverResult
    {
        Win,
        Lose
    }
    /// <summary>
    /// Управляет состоянием игры, армией, каталогом, доходом и престижем.
    /// Сохраняет изменения через <see cref="IUnitOfWork"/>.
    /// </summary>
    public class Logic : IDisposable
    {
        private Guid gameStateId;
        /// <summary>
        /// Таймер начисления дохода и попыток повышения уровня юнитов.
        /// </summary>
        public readonly GameTimer TickTimer;
        private readonly TimeSpan _baseInterval = TimeSpan.FromSeconds(4);
        private readonly object gameLock = new object();
        private bool _isDisposed;
        /// <summary>
        /// Событие поражения в игре.
        /// </summary>
        public event Action LoseGame;
        /// <summary>
        /// Событие победы в игре.
        /// </summary>
        public event Action WinGame;
        private bool _gameOver;
        private Random _rand = new Random();
        private long _gold = 500;
        /// <summary>
        /// Доход за один тик с учетом текущего уровня престижа.
        /// </summary>
        public int GoldPerTick { get; private set; }
        /// <summary>
        /// Текущее количество золота игрока
        /// </summary>
        public long Gold
        {
            get { return _gold; }
            set 
            { 
                _gold = value;
                GoldChanged?.Invoke();
            }
        }

        private const int RandomUnitBaseCost = 200;
        private const double RandomUnitCostGrowth = 1.5;
        private const int RandomUnitMaxCost = 1000000;
        /// <summary>
        /// Текущая стоимость генерации случайного юнита.
        /// </summary>
        public int RandomUnitCost { get; private set; } = RandomUnitBaseCost;
        /// <summary>
        /// Текущий уровень престижа.
        /// </summary>
        public int PrestigeLevel { get; private set; } = 0;
        private const int MaxPrestigeLevel = 3;
        private static readonly int[] PrestigeMultipliers = { 1, 3, 10, 30 };
        private static readonly int[] PrestigeIncomeRequirements = { 20000, 60000, 180000 };
        private readonly IUnitOfWorkCreate unitOfWorkCreate;
        private IUnitOfWork CreateUnitOfWork()
        {
            return unitOfWorkCreate.Create();
        }
        /// <summary>
        /// Множитель дохода для текущего уровня престижа.
        /// </summary>
        public int IncomeMultiplier => PrestigeMultipliers[PrestigeLevel];
        /// <summary>
        /// Загружает сохранённую игру или создаёт начальное состояние,
        /// подключает обработчики событий и запускает игровой таймер.
        /// </summary>
        /// <param name="unitOfWorkCreate">
        /// Объект, реализующий <see cref="IUnitOfWorkCreate"/> для доступа к хранилищу.
        /// </param>
        public Logic(IUnitOfWorkCreate unitOfWorkCreate)
        {
            this.unitOfWorkCreate = unitOfWorkCreate;
            InitializeGame();
            _isDisposed = false;
            TickTimer = new GameTimer(_baseInterval);
            SubsribeToTick(GoldTickAdd, RandomLevelUp);
            SubscribeToStateChanged(CalculateTotalYield, CheckGameOver);
            CalculateTotalYield();
            TickTimer.Start();
        }
        /// <summary>
        /// Событие изменения состояния игры.
        /// </summary>
        protected event Action StateChanged;
        /// <summary>
        /// Событие изменения баланса золота.
        /// </summary>
        protected event Action GoldChanged;
        /// <summary>
        /// Событие изменения состава армии игрока.
        /// </summary>
        protected event Action PlayerUnitsChanged;
        /// <summary>
        /// Подписывает обработчики на событие изменения общего состояния.
        /// </summary>
        /// <param name="handlers">Массив обработчиков событий.</param>
        public void SubscribeToStateChanged(params Action[] handlers)
        {
            for (int i = 0; i < handlers.Length; i++)
            {
                StateChanged += handlers[i];
            }
        }
        /// <summary>
        /// Подписывает обработчики на событие изменения количества золота.
        /// </summary>
        /// <param name="handlers">Массив обработчиков событий.</param>
        public void SubscribeToGoldChanged(params Action[] handlers)
        {
            for (int i = 0; i < handlers.Length; i++)
            {
                GoldChanged += handlers[i];
            }
        }
        /// <summary>
        /// Подписывает обработчики на событие тика таймера.
        /// </summary>
        /// <param name="handlers">Массив обработчиков событий.</param>
        public void SubsribeToTick(params Action[] handlers)
        {
            for (int i = 0; i < handlers.Length; i++)
            {
                TickTimer.OnTick += handlers[i];
            }
        }
        /// <summary>
        /// Подсчет общей доходности юнитов
        /// </summary>
        public void CalculateTotalYield()
        {
            int totalYield = 0;

            foreach (var unit in GetPlayerUnits())
            {
                int impact = unit.Yield;
                totalYield += impact;
            }

            GoldPerTick = totalYield * IncomeMultiplier;
            CheckGameOver();
        }
        /// <summary>
        /// Начисление монет за тик
        /// </summary>
        public void GoldTickAdd()
        {
            lock (gameLock)
            {
                using (var unitOfWork = CreateUnitOfWork())
                {
                    int totalYield = 0;

                    foreach (var unit in ReadPlayerUnits(unitOfWork))
                    {
                        totalYield += unit.Yield;
                    }

                    int income = totalYield * IncomeMultiplier;

                    if (income <= 0)
                    {
                        GoldPerTick = 0;
                        return;
                    }

                    long newGold = _gold + income;

                    UpdateGameState(unitOfWork, newGold, PrestigeLevel, RandomUnitCost);

                    unitOfWork.Save();

                    _gold = newGold;
                    GoldPerTick = income;
                }
            }

            GoldChanged?.Invoke();
        }
        /// <summary>
        /// Возвращает суммарный базовый доход всех юнитов армии игрока.
        /// </summary>
        /// <returns>Сумма дохода всех юнитов в армии.</returns>
        public int GetTotalYield()
        {
            return GetPlayerUnits().Select(e => e.Yield).Sum();
        }
        /// <summary>
        /// Возвращает каталог юнитов, доступных для покупки.
        /// </summary>
        /// <returns>Список</returns>
        public IReadOnlyList<Entity> GetUnitCatalog()
        {
            lock (gameLock)
            {
                return UnitCatalog.Units.ToList().AsReadOnly();
            }
        }
        /// <summary>
        /// Возвращает список купленных игроком юнитов (только для чтения).
        /// </summary>
        /// <returns>Список</returns>
        public IReadOnlyList<Entity> GetPlayerUnits()
        {
            using (var unitOfWork = CreateUnitOfWork())
            {
                return ReadPlayerUnits(unitOfWork).AsReadOnly();
            }
        }
        /// <summary>
        /// Создаёт нового юнита и добавляет его в общий каталог магазина.
        /// </summary>
        /// <param name="name">Имя юнита</param>
        /// <param name="race">Раса юнита</param>
        /// <param name="rank">Ранг юнита</param>
        /// <param name="baseYield">Базовый доход юнита</param>
        /// <param name="price">Цена юнита</param>
        public void AddUnitToCatalog(string name, Race race, Rank rank, int baseYield,  int price)
        {
            lock (gameLock)
            {
                Entity unit = new Entity(name, race, rank, baseYield, price);
                unit.IsPlayerUnit = false;

                using (var unitOfWork = CreateUnitOfWork())
                {
                    unitOfWork.Entities.Add(unit);
                    unitOfWork.Save();
                }

                UnitCatalog.AddUnit(unit);
            }

            StateChanged?.Invoke();
        }
        /// <summary>
        /// Добавляет случайного юнита заданной расы в каталог.
        /// При успехе списывает золото, повышает стоимость следующей генерации и сохраняет изменения.
        /// </summary>
        /// <param name="race">Раса создаваемого юнита из перечисления <see cref="Race"/>.</param>
        /// <returns>
        /// <see cref="AddRandomResult.Success"/> при успехе;
        /// <see cref="AddRandomResult.NotEnoughGold"/> при нехватке золота;
        /// <see cref="AddRandomResult.NoMoreUnits"/> при невозможности создать юнита.
        /// </returns>
        public AddRandomResult AddRandomUnitToCatalog(Race race)
        {
            lock (gameLock)
            {
                if (_gold < RandomUnitCost)
                {
                    return AddRandomResult.NotEnoughGold;
                }

                if (!UnitCatalog.AddUnitRandomized(race))
                {
                    return AddRandomResult.NoMoreUnits;
                }

                Entity unit = UnitCatalog.Units[UnitCatalog.Units.Count - 1];

                long newGold = _gold - RandomUnitCost;

                int newCost = Math.Min(RandomUnitMaxCost,(int)Math.Ceiling(RandomUnitCost * RandomUnitCostGrowth));

                try
                {
                    using (var unitOfWork = CreateUnitOfWork())
                    {
                        unitOfWork.Entities.Add(unit);

                        UpdateGameState(unitOfWork, newGold, PrestigeLevel, newCost);

                        unitOfWork.Save();
                    }
                }
                catch
                {
                    UnitCatalog.RemoveUnit(unit.Id);
                    throw;
                }

                _gold = newGold;
                RandomUnitCost = newCost;
            }

            GoldChanged?.Invoke();
            StateChanged?.Invoke();

            return AddRandomResult.Success;
        }
        /// <summary>
        /// Находит юнитов каталога, цена которых не превышает текущий запас золота.
        /// </summary>
        /// <returns>Список подходящих юнитов типа <see cref="Entity"/>.</returns>
        public List<Entity> GetAffordableUnits()
        {
            return UnitCatalog.Units
                .Where(u => u.Price <= _gold)
                .ToList();
        }
        /// <summary>
        /// Находит юнитов указанной расы в каталоге.
        /// </summary>
        /// <param name="race">Искомая раса из перечисления <see cref="Race"/>.</param>
        /// <returns>Список юнитов типа <see cref="Entity"/> с указанной расой.</returns>
        public List<Entity> GetUnitsByRace(Race race)
        {
            return UnitCatalog.Units
                .Where(u => u.Race == race)
                .ToList();
        }
        /// <summary>
        /// Удаляет юнита армии из хранилища без возврата золота.
        /// </summary>
        /// <param name="id">Идентификатор юнита типа <see cref="Guid"/>.</param>
        /// <returns>
        /// <see langword="true"/>, если юнит игрока найден и удалён; иначе <see langword="false"/>.
        /// </returns>
        public bool RemovePlayerUnit(Guid id)
        {
            lock (gameLock)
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
            }

            StateChanged?.Invoke();
            return true;
        }
        /// <summary>
        /// Удаляет юнита из каталога и хранилища.
        /// </summary>
        /// <param name="id">Идентификатор юнита типа <see cref="Guid"/>.</param>
        /// <returns>
        /// <see langword="true"/>, если юнит каталога найден и удалён; иначе <see langword="false"/>.
        /// </returns>
        public bool RemoveCatalogUnit(Guid id)
        {
            lock (gameLock)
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

                UnitCatalog.RemoveUnit(id);
            }

            StateChanged?.Invoke();
            return true;
        }
        /// <summary>
        /// Проверяет наличие в армии юнита с таким же именем.
        /// </summary>
        /// <param name="unit">Юнит типа <see cref="Entity"/>, имя которого проверяется.</param>
        /// <returns>
        /// <see langword="true"/>, если юнит с таким именем уже есть в армии;
        /// иначе <see langword="false"/>.
        /// </returns>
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
        /// Покупает юнита из каталога: создаёт копию для армии,
        /// списывает его цену и сохраняет изменения.
        /// </summary>
        /// <param name="unitId">Идентификатор юнита каталога типа <see cref="Guid"/>.</param>
        /// <returns>
        /// <see cref="BuyResult.Success"/> при успешной покупке;
        /// <see cref="BuyResult.NotFound"/>, если юнит отсутствует;
        /// <see cref="BuyResult.NotEnoughGold"/> при нехватке золота;
        /// <see cref="BuyResult.AlreadyOwned"/>, если юнит с таким именем уже куплен.
        /// </returns>
        public BuyResult BuyUnit(Guid unitId)
        {
            lock (gameLock)
            {
                Entity unit = UnitCatalog.GetUnitById(unitId);

                if (unit == null) return BuyResult.NotFound;
                if (unit.Price > _gold) return BuyResult.NotEnoughGold;

                using (var unitOfWork = CreateUnitOfWork())
                {
                    foreach (var playerUnit in ReadPlayerUnits(unitOfWork))
                    {
                        if (playerUnit.Name == unit.Name)
                        {
                            return BuyResult.AlreadyOwned;
                        }
                    }

                    Entity boughtUnit = unit.Clone();
                    boughtUnit.IsPlayerUnit = true;

                    long newGold = _gold - unit.Price;

                    unitOfWork.Entities.Add(boughtUnit);

                    UpdateGameState(unitOfWork, newGold, PrestigeLevel, RandomUnitCost);

                    unitOfWork.Save();

                    _gold = newGold;
                }
            }

            GoldChanged?.Invoke();
            StateChanged?.Invoke();

            return BuyResult.Success;
        }

        /// <summary>
        /// Удаляет юнита из армии, начисляет половину его цены с округлением вниз
        /// и сохраняет изменения.
        /// </summary>
        /// <param name="unitId">Идентификатор продаваемого юнита типа <see cref="Guid"/>.</param>
        /// <returns>
        /// <see langword="true"/> при успешной продаже;
        /// <see langword="false"/>, если юнит отсутствует или не принадлежит игроку.
        /// </returns>
        public bool SellPlayerUnit(Guid unitId)
        {
            lock (gameLock)
            {
                using (var unitOfWork = CreateUnitOfWork())
                {
                    Entity unit = unitOfWork.Entities.ReadById(unitId);

                    if (unit == null || !unit.IsPlayerUnit)
                    {
                        return false;
                    }

                    long newGold = _gold + unit.Price / 2;

                    unitOfWork.Entities.Delete(unitId);

                    UpdateGameState(unitOfWork, newGold, PrestigeLevel, RandomUnitCost);

                    unitOfWork.Save();

                    _gold = newGold;
                }
            }

            GoldChanged?.Invoke();
            StateChanged?.Invoke();

            return true;
        }
        /// <summary>
        /// Изменяет базовый доход и цену юнита каталога и сохраняет результат.
        /// Остальные характеристики сохраняются.
        /// </summary>
        /// <param name="id">Идентификатор юнита каталога типа <see cref="Guid"/>.</param>
        /// <param name="baseYield">
        /// Новый базовый доход типа <see cref="Int32"/>. Отрицательное значение заменяется нулём.
        /// </param>
        /// <param name="price">Новая цена типа <see cref="Int32"/>, не меньше единицы.</param>
        /// <returns>
        /// <see langword="true"/> при успешном изменении;
        /// <see langword="false"/>, если юнит отсутствует или принадлежит игроку.
        /// </returns>
        public bool EditCatalogUnit(Guid id, int baseYield, int price)
        {
            lock (gameLock)
            {
                using (var unitOfWork = CreateUnitOfWork())
                {
                    Entity old = unitOfWork.Entities.ReadById(id);

                    if (old == null || old.IsPlayerUnit)
                    {
                        return false;
                    }

                    Entity updated = new Entity(old.Name,old.Race,old.Rank,baseYield,price);

                    updated.Id = old.Id;
                    updated.Level = old.Level;
                    updated.IsPlayerUnit = false;

                    unitOfWork.Entities.Update(updated);
                    unitOfWork.Save();

                    UnitCatalog.UpdateUnit(updated);
                }
            }

            StateChanged?.Invoke();
            return true;
        }
        /// <summary>
        /// Группирует юнитов армии по расе.
        /// </summary>
        /// <returns>Словарь, где ключ — название расы, а значение — список её юнитов.</returns>
        public Dictionary<string, List<Entity>> GetPlayerUnitsByRace()
        {
            return GetPlayerUnits().GroupBy(u => u.Race.ToString())
                               .ToDictionary(g => g.Key, g => g.ToList());
        }
        /// <summary>
        /// Группирует юнитов армии по рангу.
        /// </summary>
        /// <returns>Словарь, где ключ — название ранга, а значение — список его юнитов.</returns>
        public Dictionary<string, List<Entity>> GetPlayerUnitsByRank()
        {
            return GetPlayerUnits().GroupBy(u => u.Rank.ToString())
                               .ToDictionary(g => g.Key, g => g.ToList());
        }
        /// <summary>
        /// Группирует юнитов каталога по расе.
        /// </summary>
        /// <returns>Словарь, где ключ — название расы, а значение — список её юнитов.</returns>
        public Dictionary<string, List<Entity>> GetCatalogUnitsByRace()
        {
            return UnitCatalog.Units
                              .GroupBy(u => u.Race.ToString())
                              .ToDictionary(g => g.Key, g => g.ToList());
        }
        /// <summary>
        /// Группирует юнитов каталога по рангу.
        /// </summary>
        /// <returns>Словарь, где ключ — название ранга, а значение — список его юнитов.</returns>
        public Dictionary<string, List<Entity>> GetCatalogUnitsByRank()
        {
            return UnitCatalog.Units
                              .GroupBy(u => u.Rank.ToString())
                              .ToDictionary(g => g.Key, g => g.ToList());
        }
        /// <summary>
        /// Проверяет условия окончания игры (победа при достижении 250 юнитов или поражение при отсутствии ресурсов).
        /// </summary>
        private void CheckGameOver()
        {
            if (_gameOver) return;
            int count = GetPlayerUnits().Count;

            if (count >= 250)
            {
                _gameOver = true;
                WinGame?.Invoke();
                return;
            }

            bool dead;

            if (count == 0)
            {
                dead = Gold < CheapestAvailableCost();
            }
            else
            {
                dead = Gold <= 0 && GoldPerTick <= 0;
            }

            if (dead)
            {
                _gameOver = true;
                LoseGame?.Invoke();
            }
        }
        /// <summary>
        /// Находит юнита с наименьшей ценой в каталоге
        /// </summary>
        /// <returns>Индекс самого дешевого юнита</returns>
        private int CheapestAvailableCost()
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
        /// Выбирает рандомного юнита и проводит проверку на удачу, при успехе - повышет уровень юнита
        /// </summary>
        public void RandomLevelUp()
        {
            lock (gameLock)
            {
                using (var unitOfWork = CreateUnitOfWork())
                {
                    List<Entity> units = ReadPlayerUnits(unitOfWork);

                    if (units.Count == 0) return;

                    Entity unit = units[_rand.Next(units.Count)];

                    if (unit.Level >= 99) return;

                    double successChance;

                    switch (unit.Race)
                    {
                        case Race.Человек:
                            successChance = 0.05;
                            break;

                        case Race.Нежить:
                            successChance = 0.04;
                            break;

                        case Race.Эльф:
                            successChance = 0.03;
                            break;

                        case Race.Небожитель:
                            successChance = 0.02;
                            break;

                        case Race.Демон:
                            successChance = 0.01;
                            break;

                        default:
                            successChance = 0;
                            break;
                    }

                    if (_rand.NextDouble() < successChance)
                    {
                        unit.Level++;

                        unitOfWork.Entities.Update(unit);
                        unitOfWork.Save();
                    }
                }
            }

            StateChanged?.Invoke();
        }
        /// <summary>
        /// Повышает престиж при выполнении условий
        /// </summary>
        public void Prestige()
        {
            lock (gameLock)
            {
                if (!CanPrestige) return;

                int newPrestigeLevel = PrestigeLevel + 1;
                List<Entity> oldCatalog = UnitCatalog.Units.ToList();

                try
                {
                    UnitCatalog.Clear();

                    foreach (Race race in Enum.GetValues(typeof(Race)))
                    {
                        if (!UnitCatalog.AddUnitRandomized(race))
                        {
                            throw new InvalidOperationException("Не удалось создать каталог для нового престижа.");
                        }
                    }

                    using (var unitOfWork = CreateUnitOfWork())
                    {
                        foreach (var unit in unitOfWork.Entities.ReadAll())
                        {
                            unitOfWork.Entities.Delete(unit.Id);
                        }

                        foreach (var unit in UnitCatalog.Units)
                        {
                            unitOfWork.Entities.Add(unit);
                        }

                        UpdateGameState(unitOfWork, 500, newPrestigeLevel, RandomUnitBaseCost);

                        unitOfWork.Save();
                    }
                }
                catch
                {
                    UnitCatalog.Clear();

                    foreach (var unit in oldCatalog)
                    {
                        UnitCatalog.AddUnit(unit);
                    }

                    throw;
                }

                PrestigeLevel = newPrestigeLevel;
                RandomUnitCost = RandomUnitBaseCost;
                _gold = 500;
                GoldPerTick = 0;
            }

            GoldChanged?.Invoke();
            StateChanged?.Invoke();
        }
        /// <summary>
        /// Возвращает размер доходности, требуемый для престижа
        /// </summary>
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
        /// <summary>
        /// Возвращает может ли быть повышен престиж
        /// </summary>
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
        /// <summary>
        /// Возвращает, достигнут ли максимальный престиж
        /// </summary>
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
        /// <summary>
        /// Освобождает ресурсы игрового таймера.
        /// Повторный вызов ничего не делает.
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed) return;
            TickTimer.Dispose();

            _isDisposed = true;
        }
        private void InitializeGame()
        {
            UnitCatalog.Clear();

            using (var unitOfWork = CreateUnitOfWork())
            {
                GameState state = unitOfWork.GameStates.ReadAll().SingleOrDefault();

                if (state == null)
                {
                    state = new GameState();

                    bool added = UnitCatalog.AddUnitRandomized(Race.Человек);

                    if (!added)
                    {
                        throw new InvalidOperationException(
                            "Не удалось создать первого юнита.");
                    }

                    Entity firstUnit = UnitCatalog.Units[0];

                    unitOfWork.GameStates.Add(state);
                    unitOfWork.Entities.Add(firstUnit);

                    unitOfWork.Save();
                }
                else
                {
                    foreach (var entity in unitOfWork.Entities.ReadAll())
                    {
                        if (!entity.IsPlayerUnit)
                        {
                            UnitCatalog.AddUnit(entity);
                        }
                    }
                }

                gameStateId = state.Id;
                _gold = state.Gold;
                PrestigeLevel = state.PrestigeLevel;
                RandomUnitCost = state.RandomUnitCost;
            }
        }
        private void UpdateGameState(IUnitOfWork unitOfWork, long gold, int prestigeLevel, int randomUnitCost)
        {
            GameState state = unitOfWork.GameStates.ReadById(gameStateId);

            if (state == null)
            {
                throw new InvalidOperationException("Сохранение игры не найдено.");
            }

            state.Gold = gold;
            state.PrestigeLevel = prestigeLevel;
            state.RandomUnitCost = randomUnitCost;

            unitOfWork.GameStates.Update(state);
        }
        private List<Entity> ReadPlayerUnits(IUnitOfWork unitOfWork)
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
        /// Удаляет прежних юнитов и сохранения, создаёт начальное состояние игры
        /// и каталог с одним случайным человеком.
        /// Сбрасывает показатели игры и запускает таймер с начальным интервалом.
        /// </summary>
        public void NewGame()
        {
            bool wasRunning = TickTimer.IsRunning;
            TickTimer.Stop();

            try
            {
                lock (gameLock)
                {
                    List<Entity> oldCatalog = UnitCatalog.Units.ToList();

                    try
                    {
                        UnitCatalog.Clear();

                        if (!UnitCatalog.AddUnitRandomized(Race.Человек))
                        {
                            throw new InvalidOperationException("Не удалось создать первого юнита.");
                        }

                        GameState state = new GameState();
                        Entity firstUnit = UnitCatalog.Units[0];

                        using (var unitOfWork = CreateUnitOfWork())
                        {
                            foreach (var unit in unitOfWork.Entities.ReadAll())
                            {
                                unitOfWork.Entities.Delete(unit.Id);
                            }

                            foreach (var oldState in unitOfWork.GameStates.ReadAll())
                            {
                                unitOfWork.GameStates.Delete(oldState.Id);
                            }

                            unitOfWork.GameStates.Add(state);
                            unitOfWork.Entities.Add(firstUnit);

                            unitOfWork.Save();
                        }

                        gameStateId = state.Id;
                        _gold = state.Gold;
                        PrestigeLevel = state.PrestigeLevel;
                        RandomUnitCost = state.RandomUnitCost;

                        GoldPerTick = 0;
                        _gameOver = false;
                    }
                    catch
                    {
                        UnitCatalog.Clear();

                        foreach (var unit in oldCatalog)
                        {
                            UnitCatalog.AddUnit(unit);
                        }

                        throw;
                    }
                }
            }
            catch
            {
                if (wasRunning)
                {
                    TickTimer.Start();
                }

                throw;
            }

            TickTimer.SetInterval(_baseInterval);

            GoldChanged?.Invoke();
            StateChanged?.Invoke();

            TickTimer.Start();
        }
    }
}
