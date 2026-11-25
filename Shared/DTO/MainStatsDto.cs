using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTO
{
    public class MainStatsDto
    {
        public int TotalYield { get; }
        public int PrestigeLevel { get; }
        public int IncomeMultiplier { get; }

        public MainStatsDto(int totalYield, int prestigeLevel, int incomeMultiplier)
        {
            TotalYield = totalYield;
            PrestigeLevel = prestigeLevel;
            IncomeMultiplier = incomeMultiplier;
        }
    }
}
