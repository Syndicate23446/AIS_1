using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Data;
using System.Windows.Threading;
using Model;
using Model.Enums;
using Model.Interfaces;
using Shared;

namespace ViewModel
{
    public sealed class ShopViewModel : ViewModel
    {
        private readonly ILogic logic;
        private readonly DispatcherTimer timer;
        private List<ShopUnitDto> catalog = new List<ShopUnitDto>();
        private ShopUnitDto selectedUnit;
        private Race selectedRace = Race.Человек;
        private double tickProgress;
        private string sortBy = "No Sort";
        private string groupBy = "No Group";
        private bool descending;
        private bool hideOwned;

        public BindingList<ShopUnitDto> Units { get; } = new BindingList<ShopUnitDto>();
        public ICollectionView UnitsView { get; }
        public ShopBalanceDto Balance { get; } = new ShopBalanceDto(0, 0);

        public Race[] Races { get; } = new[] { Race.Человек, Race.Эльф, Race.Нежить, Race.Небожитель, Race.Демон };

        public Race SelectedRace
        {
            get => selectedRace;
            set => SetProperty(ref selectedRace, value);
        }

        public double TickProgress
        {
            get => tickProgress;
            private set => SetProperty(ref tickProgress, value);
        }

        public ShopUnitDto SelectedUnit
        {
            get => selectedUnit;
            set
            {
                SetProperty(ref selectedUnit, value);
                BuyCommand?.RaiseCanExecuteChanged();
                EditCommand?.RaiseCanExecuteChanged();
                DeleteCommand?.RaiseCanExecuteChanged();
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
                ShowCatalog();
            }
        }

        public bool Descending
        {
            get => descending;
            set
            {
                if (descending == value) return;
                SetProperty(ref descending, value);
                ShowCatalog();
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
                    UnitsView.GroupDescriptions.Add(new PropertyGroupDescription(nameof(ShopUnitDto.Race)));
                else if (value == "Rank")
                    UnitsView.GroupDescriptions.Add(new PropertyGroupDescription(nameof(ShopUnitDto.Rank)));
                SelectedUnit = selected;
            }
        }

        public bool HideOwned
        {
            get => hideOwned;
            set
            {
                if (hideOwned == value) return;
                SetProperty(ref hideOwned, value);
                ShowCatalog();
            }
        }

        public RelayCommand BuyCommand { get; }
        public RelayCommand AddRandomCommand { get; }
        public RelayCommand EditCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public event Action<ShopUnitDto> EditRequested;
        public event Func<string, bool> ConfirmRequested;

        public ShopViewModel(ILogic logic)
        {
            this.logic = logic;
            UnitsView = CollectionViewSource.GetDefaultView(Units);
            timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
            timer.Tick += (sender, e) => TickProgress = logic.GoldPerTick > 0 ? logic.GetProgressFraction() : 0;

            BuyCommand = new RelayCommand(() => Run(Buy), () => SelectedUnit != null && !SelectedUnit.IsOwned);
            AddRandomCommand = new RelayCommand(() => Run(AddRandom));
            EditCommand = new RelayCommand(() => Run(() => EditRequested?.Invoke(SelectedUnit)), () => SelectedUnit != null);
            DeleteCommand = new RelayCommand(() => Run(Delete), () => SelectedUnit != null);
        }

        public override void Initialize(Action<ViewModel> callback)
        {
            logic.StateChanged += OnStateChanged;
            logic.GoldChanged += OnGoldChanged;
            RefreshCatalog();
            timer.Start();
            callback(this);
        }
        private void OnStateChanged() => OnUi(() => Run(RefreshCatalog));

        private void RefreshCatalog()
        {
            catalog = DtoList.Synchronize(catalog, logic.GetUnitCatalog(), x => x.Id,
                (current, source) => current.UpdateFrom(source));
            UpdateBalance();
            ShowCatalog();
        }

        private void OnGoldChanged(long value) => OnUi(UpdateBalance);

        private void UpdateBalance()
        {
            Balance.UpdateFrom(new ShopBalanceDto(logic.Gold, logic.RandomUnitCost));
        }

        private void ShowCatalog()
        {
            var selected = SelectedUnit;
            IEnumerable<ShopUnitDto> rows = catalog;
            if (HideOwned) rows = rows.Where(x => !x.IsOwned);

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

        private void Buy()
        {
            if (SelectedUnit == null) return;
            switch (logic.BuyUnit(SelectedUnit.Id))
            {
                case BuyResult.Success: Status = "Unit bought."; break;
                case BuyResult.AlreadyOwned: Status = "Unit is already in the army."; break;
                case BuyResult.NotEnoughGold: Status = "Not enough gold."; break;
                case BuyResult.NotFound: Status = "Unit not found."; break;
            }
        }

        private void AddRandom()
        {
            switch (logic.AddRandomUnitToCatalog(SelectedRace))
            {
                case AddRandomResult.Success: Status = "Unit added to catalog."; break;
                case AddRandomResult.NotEnoughGold: Status = $"Required: {logic.RandomUnitCost} gold."; break;
                case AddRandomResult.NoMoreUnits: Status = "All units of this race are already in the catalog."; break;
            }
        }

        private void Delete()
        {
            var row = SelectedUnit;
            if (row == null || ConfirmRequested?.Invoke($"Delete {row.Name} from catalog?") != true) return;
            Status = logic.RemoveCatalogUnit(row.Id) ? "Unit removed." : "Unit not found.";
        }

        public override void Dispose()
        {
            timer.Stop();
            logic.StateChanged -= OnStateChanged;
            logic.GoldChanged -= OnGoldChanged;
            base.Dispose();
        }
    }
}
