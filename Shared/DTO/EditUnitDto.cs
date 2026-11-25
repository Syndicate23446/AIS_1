using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class EditUnitDto
    {
        public Guid Id {  get; }
        public int BaseYield { get; }
        public int Price { get; }

        public EditUnitDto(Guid id, int baseYield, int price) 
        {
            Id = id;
            BaseYield = baseYield; 
            Price = price;
        }
    }
}
