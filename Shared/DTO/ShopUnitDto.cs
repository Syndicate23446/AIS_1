using System;

namespace Shared
{
    public class ShopUnitDto
    {
        public Guid Id { get; }
        public string Name { get; }
        public string Race { get; }
        public string Rank { get; }
        public int Level { get; }
        public int BaseYield { get; }
        public int Yield { get; }
        public int Price { get; }
        public bool IsOwned { get; }

        public ShopUnitDto(Guid id, string name, string race, string rank, int level, int baseYield, int calculatedYield, int price, bool isOwned)
        {
            Id = id;
            Name = name;
            Race = race;
            Rank = rank;
            Level = level;
            BaseYield = baseYield;
            Yield = calculatedYield;
            Price = price;
            IsOwned = isOwned;
        }
    }
}
