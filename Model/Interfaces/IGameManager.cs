
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Interfaces
{
    /// <summary>
    /// Управление игровой сессией: золото, исход игры, уведомления об изменениях.
    /// </summary>
    public interface IGameManager
    {
        /// <summary>
        /// Текущее количество золота игрока.
        /// </summary>
        long Gold { get; }

        /// <summary>
        /// Событие поражения в игре.
        /// </summary>
        event Action LoseGame;

        /// <summary>
        /// Событие победы в игре.
        /// </summary>
        event Action WinGame;

        /// <summary>
        /// Подписывает обработчики на событие изменения общего состояния.
        /// </summary>
        void SubscribeToStateChanged(params Action[] handlers);

        /// <summary>
        /// Подписывает обработчики на событие изменения количества золота.
        /// </summary>
        void SubscribeToGoldChanged(params Action[] handlers);

        /// <summary>
        /// Старт новой игры: сброс состояния, создание нового юнита и сохранение.
        /// </summary>
        void NewGame();
    }
}

