using Shared.DTO;
using System;
using System.Collections.Generic;

namespace Shared
{
    public interface IConsoleView
    {
        event Action<ShopUnitDto> BuyRequest;
        event Action AddRandomRequest;
        event Action<EditUnitDto> EditRequest;
        event Action<ShopUnitDto> RemoveRequest;
        event Action CatalogRequest;
        event Action ArmyRequest;
        event Action<ArmyUnitDto> SellRequest;
        event Action PrestigeInfoRequest;
        event Action PrestigeRequest;
        void SetHeader(ConsoleHeaderDto header);
        void ShowMessage(string message);
        string ReadRace(string[] raceNames);
        void SetCatalog(IReadOnlyList<ShopUnitDto> units);
        void SetArmy(IReadOnlyList<ArmyUnitDto> units);
        void SetPrestigeInfo(PrestigeDto info);
        void OnWinGame();
        void OnGameOver();
    }
}
