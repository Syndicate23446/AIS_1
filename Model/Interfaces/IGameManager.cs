using Shared;
using Shared.DTO;
using System;

namespace Model.Interfaces
{
    /// <summary>
    /// Управление игровой сессией: золото, исход игры, уведомления об изменениях.
    /// </summary>
    public interface IGameManager
    {
        event EventHandler<ValueEventArgs<ConsoleHeaderDto>> ConsoleHeaderInfo;
        event EventHandler<ValueEventArgs<ShopBalanceDto>> ShopBalanceInfo;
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
        event Action StateChanged;

        /// <summary>
        /// Подписывает обработчики на событие изменения количества золота.
        /// </summary>
        event Action GoldChanged;

        /// <summary>
        /// Старт новой игры: сброс состояния, создание нового юнита и сохранение.
        /// </summary>
        void NewGame();
        void RequestConsoleHeader();
        void RequestShopBalance();
    }
}

