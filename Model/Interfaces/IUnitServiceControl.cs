using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Interfaces
{
    /// <summary>
    /// Работа с юнитами: добавление, удаление и редактирование юнитов в каталоге и армии игрока. 
    /// </summary>
    public interface IUnitServiceControl
    {
        /// <summary>
        /// Добавляет нового юнита в общий каталог.
        /// </summary>
        void AddUnitToCatalog(string name, Race race, Rank rank, int baseYield, int price);

        /// <summary>
        /// Удаляет юнита из армии игрока.
        /// </summary>
        bool RemovePlayerUnit(Guid id);

        /// <summary>
        /// Удаляет юнита из каталога.
        /// </summary>
        bool RemoveCatalogUnit(Guid id);

        /// <summary>
        /// Редактирует характеристики юнита в каталоге.
        /// </summary>
        bool EditCatalogUnit(Guid id, int baseYield, int price);
    }
}
