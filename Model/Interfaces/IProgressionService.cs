using Shared;
using Shared.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Interfaces
{
    /// <summary>
    /// Прогрессия игрока: престиж и связанные с ним множители.
    /// </summary>
    public interface IProgressionService
    {
        event EventHandler<ValueEventArgs<MainStatsDto>> MainStatsInfo;
        event EventHandler<ValueEventArgs<PrestigeDto>> PrestigeInfo;
        
        /// <summary>
        /// Текущий уровень престижа.
        /// </summary>
        int PrestigeLevel { get; }

        /// <summary>
        /// Текущий множитель дохода в зависимости от уровня престижа.
        /// </summary>
        int IncomeMultiplier { get; }

        /// <summary>
        /// Доходность, требуемая для перехода на следующий уровень престижа.
        /// </summary>
        int PrestigeIncomeRequirement { get; }

        /// <summary>
        /// Достигнут ли максимальный уровень престижа.
        /// </summary>
        bool IsMaxPrestige { get; }

        /// <summary>
        /// Можно ли повысить престиж при текущей доходности за тик.
        /// </summary>
        bool CanPrestige { get; }

        /// <summary>
        /// Повышает престиж при выполнении условий.
        /// </summary>
        /// <returns>true, если уровень престижа повышен, иначе false.</returns>
        bool Prestige();
        void RequestPrestigeInfo();
        void RequestMainStats();
    }
}

