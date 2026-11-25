using System;

namespace Shared.DTO
{
    public class ArmyUnitDto
    {
        public Guid Id { get; }
        public string Name { get; }
        public string Race { get; }
        public string Rank { get; }
        public int Level { get; }
        public int Yield { get; }
        public int Price { get; }
        public int SalePrice { get; }

        public ArmyUnitDto(Guid id, string name, string race, string rank, int level, int yieldValue, int price, int salePrice)
        {
            Id = id;
            Name = name;
            Race = race;
            Rank = rank;
            Level = level;
            Yield = yieldValue;
            Price = price;
            SalePrice = salePrice;
        }
    }
}
