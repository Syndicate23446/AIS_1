using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Interfaces
{
    /// <summary>
    /// Работа с юнитами: запросы к каталогу и армии игрока, группировка и фильтрация.
    /// </summary>
    public interface IUnitServiceRequest
    {
        /// <summary>
        /// Возвращает каталог доступных юнитов.
        /// </summary>
        IReadOnlyList<Entity> GetUnitCatalog();

        /// <summary>
        /// Возвращает список купленных юнитов игрока.
        /// </summary>
        IReadOnlyList<Entity> GetPlayerUnits();

        /// <summary>
        /// Возвращает юнитов каталога, цена которых не превышает текущее золото игрока.
        /// </summary>
        List<Entity> GetAffordableUnits();

        /// <summary>
        /// Возвращает юнитов каталога указанной расы.
        /// </summary>
        List<Entity> GetUnitsByRace(Race race);

        /// <summary>
        /// Группирует армию игрока по расам.
        /// </summary>
        Dictionary<string, List<Entity>> GetPlayerUnitsByRace();

        /// <summary>
        /// Группирует армию игрока по рангам.
        /// </summary>
        Dictionary<string, List<Entity>> GetPlayerUnitsByRank();

        /// <summary>
        /// Группирует каталог юнитов по расам.
        /// </summary>
        Dictionary<string, List<Entity>> GetCatalogUnitsByRace();

        /// <summary>
        /// Группирует каталог юнитов по рангам.
        /// </summary>
        Dictionary<string, List<Entity>> GetCatalogUnitsByRank();

        /// <summary>
        /// Общая доходность юнитов игрока (без множителя престижа).
        /// </summary>
        int GetTotalYield();

        /// <summary>
        /// Проверяет наличие юнита в армии игрока по имени.
        /// </summary>
        bool IsUnitOwnedbyName(Entity unit);
    }
}
