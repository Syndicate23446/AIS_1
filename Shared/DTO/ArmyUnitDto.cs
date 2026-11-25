using System;

namespace Shared.DTO
{
    public class ArmyUnitDto
    {
        /// <summary>
        /// Уникальный идентификатор юнита.
        /// </summary>
        public Guid Id { get; }
        /// <summary>
        /// Имя юнита для отображения игроку.
        /// </summary>
        public string Name { get; }
        /// <summary>
        /// Название расы юнита.
        /// </summary>
        public string Race { get; }
        /// <summary>
        /// Название ранга юнита.
        /// </summary>
        public string Rank { get; }
        /// <summary>
        /// Текущий уровень юнита.
        /// </summary>
        public int Level { get; }
        /// <summary>
        /// Доход юнита за тик с учётом его уровня и ранга, до применения престижа.
        /// </summary>
        public int Yield { get; }
        /// <summary>
        /// Цена покупки юнита в золотых.
        /// </summary>
        public int Price { get; }
        /// <summary>
        /// Сумма золота за продажу юнита, равная половине цены покупки с округлением вниз.
        /// </summary>
        public int SalePrice { get; }

        /// <summary>
        /// Сохраняет характеристики купленного юнита для отображения в составе армии.
        /// </summary>
        /// <param name="id">Идентификатор купленного юнита в армии игрока.</param>
        /// <param name="name">Имя юнита.</param>
        /// <param name="race">Название расы юнита.</param>
        /// <param name="rank">Название ранга юнита.</param>
        /// <param name="level">Текущий уровень юнита.</param>
        /// <param name="yieldValue">Доход юнита за тик с учётом его уровня и ранга.</param>
        /// <param name="price">Цена покупки юнита в золотых.</param>
        /// <param name="salePrice">Количество золота, которое игрок получит при продаже юнита.</param>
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
