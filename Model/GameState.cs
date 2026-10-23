using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Model
{
    /// <summary>
    /// Хранит сохраняемые показатели игры: золото, престиж и стоимость генерации юнита.
    /// </summary>
    [Table("GameStates")]
    public class GameState : IDomainObject
    {
        /// <summary>
        /// Создаёт состояние новой игры с новым идентификатором,
        /// 500 единицами золота, нулевым престижем и стоимостью генерации 200.
        /// </summary>
        public GameState() 
        {
            Id = Guid.NewGuid();
            Gold = 500;
            PrestigeLevel = 0;
            RandomUnitCost = 200;
        }
        /// <summary>
        /// Уникальный идентификатор состояния игры.
        /// </summary>
        public Guid Id { get; private set; }
        /// <summary>
        /// Сохранённое количество золота игрока.
        /// </summary>
        public long Gold { get; set; }
        /// <summary>
        /// Сохранённый уровень престижа.
        /// </summary>
        public int PrestigeLevel { get; set; }
        /// <summary>
        /// Сохранённая стоимость добавления случайного юнита в каталог.
        /// </summary>
        public int RandomUnitCost { get; set; }
    }
}
