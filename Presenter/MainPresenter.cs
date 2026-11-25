using Model;
using Model.Interfaces;
using Shared;
using Shared.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presenter
{
    internal class MainPresenter : IDisposable
    {
        private readonly IMainView _mainView;
        private readonly ILogic _logic;

        public MainPresenter(IMainView mainView, ILogic logic)
        {
            _mainView = mainView;
            _logic = logic;

            _mainView.TickProgressRequest += OnTickProgressRequest;
            _mainView.SellRequest += OnSellRequest;
            _mainView.PrestigeRequest += OnPrestigeRequest;
            _logic.StateChanged += UpdateArmy;
            _logic.StateChanged += UpdateStats;
            _logic.GoldChanged += UpdateGold;
            _logic.WinGame += _mainView.OnWinGame;
            _logic.LoseGame += _mainView.OnGameOver;

            UpdateArmy();
            UpdateStats();
            UpdateGold();
        }

        private void OnSellRequest(Guid unitId)
        {
            if (_logic.SellPlayerUnit(unitId)) _mainView.SellSuccess();
        }
        public void UpdateArmy()
        {
            _mainView.ShowArmy(_logic.GetPlayerUnits());
        }
        private void UpdateGold()
        {
            _mainView.ShowGold(_logic.Gold);
        }

        private void UpdateStats()
        {
            var stats = new MainStatsDto(_logic.GetTotalYield(), _logic.PrestigeLevel, _logic.IncomeMultiplier);

            _mainView.ShowStats(stats);
        }
        private void OnPrestigeRequest()
        {
            if (_logic.IsMaxPrestige)
            {
                _mainView.ShowError("You reached max prestige level.");
                return;
            }

            if (!_logic.CanPrestige)
            {
                _mainView.ShowError($"Income per tick: {_logic.GoldPerTick}. Required for prestige: {_logic.PrestigeIncomeRequirement}.");
                return;
            }

            if (!_mainView.ConfirmPrestige()) return;

            if (!_logic.Prestige()) _mainView.ShowError("Prestige is no longer available.");
        }
        private void OnTickProgressRequest()
        {
            double progress = 0;

            if (_logic.GoldPerTick > 0)
                progress = _logic.GetProgressFraction();

            _mainView.ShowTickProgress(progress);
        }
        public void Dispose()
        {
            _mainView.TickProgressRequest -= OnTickProgressRequest;
            _mainView.SellRequest -= OnSellRequest;
            _mainView.PrestigeRequest -= OnPrestigeRequest;
            _logic.StateChanged -= UpdateArmy;
            _logic.StateChanged -= UpdateStats;
            _logic.GoldChanged -= UpdateGold;
           _logic.WinGame -= _mainView.OnWinGame;
            _logic.LoseGame -= _mainView.OnGameOver;
        }
    }
}
