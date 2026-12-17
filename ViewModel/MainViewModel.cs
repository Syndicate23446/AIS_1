using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Data;
using System.Windows.Threading;
using Model.Interfaces;
using Shared.DTO;

namespace ViewModel
{
    public sealed class MainViewModel : ViewModel
    {
        private readonly ILogic logic;
        private readonly DispatcherTimer timer;
        private List<ArmyUnitDto> army = new List<ArmyUnitDto>();
        private ArmyUnitDto selectedUnit;
        private long gold;
        private double tickProgress;
        private string sortBy = "No Sort";
        private string groupBy = "No Group";
        private bool descending;

        public BindingList<ArmyUnitDto> Units { get; } = new BindingList<ArmyUnitDto>();
        public ICollectionView UnitsView { get; }
        public MainStatsDto Stats { get; } = new MainStatsDto(0, 0, 1);

        public long Gold
        {
            get => gold;
            private set => SetProperty(ref gold, value);
        }

        public double TickProgress
        {
            get => tickProgress;
            private set => SetProperty(ref tickProgress, value);
        }

        public ArmyUnitDto SelectedUnit
        {
            get => selectedUnit;
            set
            {
                SetProperty(ref selectedUnit, value);
                SellCommand?.RaiseCanExecuteChanged();
            }
        }

        public string[] SortOptions { get; } = new[] { "No Sort", "Name", "Level", "Yield", "Price" };
        public string[] GroupOptions { get; } = new[] { "No Group", "Race", "Rank" };

        public string SortBy
        {
            get => sortBy;
            set
            {
                if (sortBy == value) return;
                SetProperty(ref sortBy, value);
                ShowArmy();
            }
        }

        public bool Descending
        {
            get => descending;
            set
            {
                if (descending == value) return;
                SetProperty(ref descending, value);
                ShowArmy();
            }
        }

        public string GroupBy
        {
            get => groupBy;
            set
            {
                if (groupBy == value) return;
                SetProperty(ref groupBy, value);

                var selected = SelectedUnit;
                UnitsView.GroupDescriptions.Clear();
                if (value == "Race")
                    UnitsView.GroupDescriptions.Add(new PropertyGroupDescription(nameof(ArmyUnitDto.Race)));
                else if (value == "Rank")
                    UnitsView.GroupDescriptions.Add(new PropertyGroupDescription(nameof(ArmyUnitDto.Rank)));
                SelectedUnit = selected;
            }
        }

        public RelayCommand SellCommand { get; }
        public RelayCommand ShopCommand { get; }
        public RelayCommand PrestigeCommand { get; }
        public event Action ShopRequested;
        public event Func<string, bool> ConfirmRequested;
        public event Action<string> GameFinished;

        public MainViewModel(ILogic logic)
        {
            this.logic = logic;
            UnitsView = CollectionViewSource.GetDefaultView(Units);
            timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
            timer.Tick += (sender, e) => TickProgress = logic.GoldPerTick > 0 ? logic.GetProgressFraction() : 0;

            SellCommand = new RelayCommand(() => Run(Sell), () => SelectedUnit != null);
            ShopCommand = new RelayCommand(() => Run(() => ShopRequested?.Invoke()));
            PrestigeCommand = new RelayCommand(() => Run(Prestige));
        }

        public override void Initialize(Action<ViewModel> callback)
        {
            logic.UpdateArmyE += OnArmy;
            logic.MainStatsInfo += OnStats;
            logic.GoldChanged += OnGoldChanged;
            logic.WinGame += OnWin;
            logic.LoseGame += OnLose;

            Gold = logic.Gold;
            UpdateArmy(logic.GetPlayerUnits());
            Stats.UpdateFrom(new MainStatsDto(logic.GetTotalYield(), logic.PrestigeLevel, logic.IncomeMultiplier));
            timer.Start();
            callback(this);
        }

        private void OnArmy(IReadOnlyList<ArmyUnitDto> rows)
        {
            OnUi(() => Run(() => UpdateArmy(rows)));
        }

        private void UpdateArmy(IReadOnlyList<ArmyUnitDto> rows)
        {
            army = DtoList.Synchronize(army, rows, x => x.Id, (current, source) => current.UpdateFrom(source));
            ShowArmy();
        }

        private void ShowArmy()
        {
            var selected = SelectedUnit;
            IEnumerable<ArmyUnitDto> rows = army;
            switch (SortBy)
            {
                case "Name": rows = rows.OrderBy(x => x.Name); break;
                case "Level": rows = rows.OrderBy(x => x.Level); break;
                case "Yield": rows = rows.OrderBy(x => x.Yield); break;
                case "Price": rows = rows.OrderBy(x => x.Price); break;
            }

            if (Descending && SortBy != "No Sort") rows = rows.Reverse();

            DtoList.ReplaceRows(Units, rows.ToList());
            if (GroupBy != "No Group") UnitsView.Refresh();
            SelectedUnit = selected != null && Units.Contains(selected) ? selected : null;
        }

        private void OnGoldChanged(long value) => OnUi(() => Gold = logic.Gold);
        private void OnStats(MainStatsDto stats) => OnUi(() => Stats.UpdateFrom(stats));
        private void OnWin() => OnUi(() => GameFinished?.Invoke("Win! You Got 250 Units!"));
        private void OnLose() => OnUi(() => GameFinished?.Invoke("Lose! Game Over"));

        private void Sell()
        {
            if (SelectedUnit == null) return;
            Status = logic.SellPlayerUnit(SelectedUnit.Id) ? "Unit Sold." : "Unit not found.";
        }

        private void Prestige()
        {
            if (logic.IsMaxPrestige)
            {
                Status = "Max prestige reached.";
                return;
            }
            if (!logic.CanPrestige)
            {
                Status = $"Income per tick: {logic.GoldPerTick}. Required: {logic.PrestigeIncomeRequirement}.";
                return;
            }
            if (ConfirmRequested?.Invoke("Prestige will reset the army and catalog. Continue?") != true) return;
            Status = logic.Prestige() ? "Prestige level increased." : "Prestige not available.";
        }

        public override void Dispose()
        {
            timer.Stop();
            logic.UpdateArmyE -= OnArmy;
            logic.MainStatsInfo -= OnStats;
            logic.GoldChanged -= OnGoldChanged;
            logic.WinGame -= OnWin;
            logic.LoseGame -= OnLose;
            base.Dispose();
        }
    }
}
