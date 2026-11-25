using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTO
{
    public class ConsoleHeaderDto
    {
        public long Gold { get; }
        public int GoldPerTick { get; }
        public int RandomUnitCost { get; }

        public ConsoleHeaderDto(long gold, int goldPerTick, int randomUnitCost)
        {
            Gold = gold;
            GoldPerTick = goldPerTick;
            RandomUnitCost = randomUnitCost;
        }
    }
}
