using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTO
{
    public class PrestigeDto
    {
        public int Level { get; }
        public int IncomeMultiplier { get; }
        public int RequiredIncome { get; }
        public bool IsMaxPrestige { get; }
        public bool CanPrestige { get; }

        public PrestigeDto(int level, int incomeMultiplier, int requiredIncome, bool isMaxPrestige, bool canPrestige)
        {
            Level = level;
            IncomeMultiplier = incomeMultiplier;
            RequiredIncome = requiredIncome;
            IsMaxPrestige = isMaxPrestige;
            CanPrestige = canPrestige;
        }
    }
}
