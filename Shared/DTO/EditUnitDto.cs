using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class EditUnitDto
    {
        /// <summary>
        /// Идентификатор редактируемого юнита каталога.
        /// </summary>
        public Guid Id {  get; }
        /// <summary>
        /// Базовый доход юнита за тик до применения модификаторов уровня и ранга.
        /// </summary>
        public int BaseYield { get; }
        /// <summary>
        /// Цена покупки, заданная для юнита каталога, в золотых.
        /// </summary>
        public int Price { get; }

        /// <summary>
        /// Объединяет идентификатор юнита каталога с редактируемыми значениями базового дохода и цены.
        /// </summary>
        /// <param name="id">Идентификатор юнита в каталоге магазина.</param>
        /// <param name="baseYield">Базовый доход юнита до применения модификаторов уровня и ранга.</param>
        /// <param name="price">Цена покупки юнита в золотых.</param>
        public EditUnitDto(Guid id, int baseYield, int price) 
        {
            Id = id;
            BaseYield = baseYield; 
            Price = price;
        }
    }
}
