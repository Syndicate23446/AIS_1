using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTO
{
    public class MainStatsDto
    {
        /// <summary>
        /// Суммарный доход армии за тик до применения множителя престижа.
        /// </summary>
        public int TotalYield { get; }
        /// <summary>
        /// Текущий уровень престижа игрока.
        /// </summary>
        public int PrestigeLevel { get; }
        /// <summary>
        /// Множитель дохода за тик для текущего уровня престижа.
        /// </summary>
        public int IncomeMultiplier { get; }

        /// <summary>
        /// Сохраняет доход армии и показатели престижа для главного окна.
        /// </summary>
        /// <param name="totalYield">Сумма доходов юнитов армии до применения множителя престижа.</param>
        /// <param name="prestigeLevel">Текущий уровень престижа игрока.</param>
        /// <param name="incomeMultiplier">Множитель дохода за тик, действующий на текущем уровне престижа.</param>
        public MainStatsDto(int totalYield, int prestigeLevel, int incomeMultiplier)
        {
            TotalYield = totalYield;
            PrestigeLevel = prestigeLevel;
            IncomeMultiplier = incomeMultiplier;
        }
    }
}
