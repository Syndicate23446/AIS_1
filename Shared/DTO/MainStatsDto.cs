using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTO
{
    public class MainStatsDto : DtoBase
    {
        /// <summary>
        /// Суммарный доход армии за тик до применения множителя престижа.
        /// </summary>
        private int _totalYield;
        public int TotalYield { get => _totalYield; private set => SetProperty(ref _totalYield, value); }
        /// <summary>
        /// Текущий уровень престижа игрока.
        /// </summary>
        private int _prestigeLevel;
        public int PrestigeLevel { get => _prestigeLevel; private set => SetProperty(ref _prestigeLevel, value); }
        /// <summary>
        /// Множитель дохода за тик для текущего уровня престижа.
        /// </summary>
        private int _incomeMultiplier;
        public int IncomeMultiplier { get => _incomeMultiplier; private set => SetProperty(ref _incomeMultiplier, value); }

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
        public void UpdateFrom(MainStatsDto source)
        {
            TotalYield = source.TotalYield;
            PrestigeLevel = source.PrestigeLevel;
            IncomeMultiplier = source.IncomeMultiplier;
        }
    }
}
