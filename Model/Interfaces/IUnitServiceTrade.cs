using Model.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Interfaces
{
    /// <summary>
    /// Работа с юнитами: покупка и продажа
    /// </summary>
    public interface IUnitServiceTrade
    {
        /// <summary>
        /// Покупает юнита из каталога, если хватает золота.
        /// </summary>
        BuyResult BuyUnit(Guid unitId);

        /// <summary>
        /// Продаёт юнита из армии за половину цены.
        /// </summary>
        /// <returns>false, если юнит не найден.</returns>
        bool SellPlayerUnit(Guid unitId);

        /// <summary>
        /// Добавляет случайного юнита в каталог за золото.
        /// </summary>
        AddRandomResult AddRandomUnitToCatalog(Race race);
    }
}
