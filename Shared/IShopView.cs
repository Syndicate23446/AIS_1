using System;
using System.Collections.Generic;

namespace Shared
{
    public interface IShopView
    {
        event Action<Guid> BuyRequest;
        event Action<string> AddRandomRequest;
        event Action<Guid> RemoveRequest;
        event Action<EditUnitDto> EditRequest;
        void PurchaseSuccess();
        void PurchaseError(string msg);
        void ShowBalance(ShopBalanceDto balanceDto);
        void ShowCatalog(IReadOnlyList<ShopUnitDto> units);
        void SetAvailableRaces(string[] raceNames);
    }
}
