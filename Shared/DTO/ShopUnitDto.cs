using System;

namespace Shared
{
    public class ShopUnitDto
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
        /// Базовый доход юнита за тик до применения модификаторов уровня и ранга.
        /// </summary>
        public int BaseYield { get; }
        /// <summary>
        /// Доход юнита за тик с учётом его уровня и ранга, до применения престижа.
        /// </summary>
        public int Yield { get; }
        /// <summary>
        /// Цена покупки юнита в золотых.
        /// </summary>
        public int Price { get; }
        /// <summary>
        /// Признак того, что в армии уже есть юнит с таким именем.
        /// </summary>
        public bool IsOwned { get; }

        /// <summary>
        /// Сохраняет характеристики юнита каталога и признак его наличия в армии игрока.
        /// </summary>
        /// <param name="id">Идентификатор юнита в каталоге магазина.</param>
        /// <param name="name">Имя юнита.</param>
        /// <param name="race">Название расы юнита.</param>
        /// <param name="rank">Название ранга юнита.</param>
        /// <param name="level">Текущий уровень юнита.</param>
        /// <param name="baseYield">Базовый доход юнита до применения модификаторов уровня и ранга.</param>
        /// <param name="calculatedYield">Рассчитанный доход юнита за тик с учётом его уровня и ранга.</param>
        /// <param name="price">Цена покупки юнита в золотых.</param>
        /// <param name="isOwned">Признак наличия юнита с таким именем в армии игрока.</param>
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
