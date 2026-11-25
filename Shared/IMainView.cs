using Shared.DTO;
using System;
using System.Collections.Generic;

namespace Shared
{
    public interface IMainView
    {
        event Action<Guid> SellRequest;
        event Action PrestigeRequest;
        event Action TickProgressRequest;
        void SellSuccess();
        void ShowArmy(IReadOnlyList<ArmyUnitDto> units);
        void ShowGold(long gold);
        void ShowStats(MainStatsDto stats);
        bool ConfirmPrestige();
        void ShowError(string message);
        void OnWinGame();
        void OnGameOver();
        void ShowTickProgress(double progress);
    }
}
