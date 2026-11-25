using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class ShopBalanceDto
    {
        /// <summary>
        /// Текущий запас золота игрока.
        /// </summary>
        public long Gold { get; }
        /// <summary>
        /// Текущая стоимость добавления случайного юнита в каталог, в золотых.
        /// </summary>
        public int RandomUnitCost { get; }

        /// <summary>
        /// Сохраняет баланс игрока и стоимость генерации для отображения в магазине.
        /// </summary>
        /// <param name="gold">Текущий запас золота игрока.</param>
        /// <param name="randomUnitCost">Текущая стоимость добавления случайного юнита, в золотых.</param>
        public ShopBalanceDto(long gold, int randomUnitCost) 
        {
            Gold = gold;
            RandomUnitCost = randomUnitCost;
        }
    }
}
