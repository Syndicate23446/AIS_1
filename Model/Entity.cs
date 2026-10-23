using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Model
{
    internal class NameListAttribute : Attribute 
    {
        public string[] Names { get; }
        public NameListAttribute(params string[] names) => Names = names;
    }
    /// <summary>
    /// Возможные расы юнитов.
    /// </summary>
    public enum Race
    {
        [NameList("Крестьянин", "Пехотинец", "Рыцарь", "Ополченец", "Аристократ")]
        Человек,
        [NameList("Альва", "Высший эльф", "Ночной эльф", "Ваньяр", "Нандор")]
        Эльф,
        [NameList("Скелет", "Зомби", "Призрак", "Вампир", "Вурдалак")]
        Нежить,

        [NameList("Ангел", "Серафим", "Архонт", "Архангел", "Вестник")]
        Небожитель,

        [NameList("Дьявол", "Ифрит", "Жнец", "Истязатель", "Лорд Демон")]
        Демон
    }
    /// <summary>
    /// Ранги юнитов, влияющие на их доход.
    /// </summary>
    public enum Rank 
    {
        Обычный,
        Опытный,
        Ветеран
    }
    /// <summary>
    /// Представляет юнита каталога или армии игрока и его характеристики.
    /// </summary>
    [Table("Entities")]
    public class Entity : IDomainObject
    {
        /// <summary>
        /// Создаёт юнита с новым идентификатором и первым уровнем.
        /// </summary>
        public Entity() { Id = Guid.NewGuid(); Level = 1; }

        /// <summary>
        /// Создаёт нового юнита с указанными характеристиками. Уровень устанавливается в 1.
        /// </summary>
        /// <param name="name">Имя юнита. Не может быть пустым.</param>
        /// <param name="race">Раса юнита.</param>
        /// <param name="rank">Ранг юнита.</param>
        /// <param name="baseYield">Базовый доход.</param>
        /// <param name="price">Цена. Должна быть не меньше 1.</param>
        public Entity(string name, Race race, Rank rank, int baseYield, int price)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя не может быть пустым");
            if (price < 1)
                throw new ArgumentException("Цена должна быть >= 1");

            Id = Guid.NewGuid();
            Name = name;
            Race = race;
            Rank = rank;
            Yield = baseYield;
            Price = price;
            Level = 1;
        }
        /// <summary>
        /// Создаёт копию существующего юнита с новым идентификатором.
        /// Используется при покупке, чтобы копия в армии не ссылалась на шаблон каталога.
        /// </summary>
        /// <param name="entity">Сущность Entity</param>
        public Entity(Entity entity)
        {
            Id = Guid.NewGuid();
            Name = entity.Name;
            Race = entity.Race;
            Rank = entity.Rank;
            Yield = entity.GetBaseYield();
            Price = entity.Price;
            Level = entity.Level;
        }
        /// <summary>
        /// Уникальный идентификатор сущности.
        /// </summary>
        public Guid Id { get; set; }
        /// <summary>
        /// Раса сущности
        /// </summary>
        public Race Race { get; set; }
        /// <summary>
        /// Ранг сущности
        /// </summary>
        public Rank Rank { get; set; }
        /// <summary>
        /// Имя сущности.
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Цена покупки юнита.
        /// </summary>
        public int Price { get; set; }
        /// <summary>
        /// Указывает, принадлежит ли юнит армии игрока.
        /// Значение <see langword="false"/> обозначает юнита каталога.
        /// </summary>
        public bool IsPlayerUnit { get; set; } = false;
        private int _level;
        /// <summary>
        /// Текущий уровень юнита (от 1 до 99).
        /// </summary>
        public int Level
        {
            get { return _level; }
            set
            {
                if (value < 1)
                {
                    _level = 1;
                }
                else if (value > 99)
                {
                    _level = 99;
                }
                else
                {
                    _level = value;
                }
            }
        }

        private int _baseYield;
        /// <summary>
        /// Базовый доход без учёта уровня и ранга.
        /// Отрицательное значение заменяется нулём.
        /// </summary>
        public int BaseYield
        {
            get => _baseYield;
            set => _baseYield = value < 0 ? 0 : value;
        }
        /// <summary>
        /// При чтении возвращает доход с учётом уровня и ранга.
        /// При присваивании устанавливает базовый доход.
        /// Не сохраняется в отдельном поле базы данных.
        /// </summary>
        [NotMapped]
        public int Yield
        {
            get
            {
                if (Level <= 0)
                    return 0;

                int impact = (int)Math.Round(_baseYield * (((Level - 1) * 2 / 100.0) + 1));

                if (Rank == Rank.Опытный)
                    impact = (int)Math.Round(impact * 1.5);
                else if (Rank == Rank.Ветеран)
                    impact = impact * 2;

                return impact;
            }
            set
            {
                _baseYield = value < 0 ? 0 : value;
            }
        }
        /// <summary>
        /// Возвращает базовый доход юнита без учета модификаторов уровня и ранга.
        /// </summary>
        /// <returns>Базовое значение дохода.</returns>
        public int GetBaseYield() => _baseYield;

        /// <summary>
        /// Создаёт независимую копию характеристик юнита с новым идентификатором.
        /// Признак принадлежности игроку не копируется.
        /// </summary>
        /// <returns>Новый объект <see cref="Entity"/>.</returns>
        public Entity Clone()
        {
            return new Entity(this);
        }
        /// <summary>
        /// Формирует краткое описание юнита для отображения в консоли.
        /// </summary>
        /// <returns>Строка с расой, именем, уровнем, рангом и ценой юнита.</returns>
        public string Info() { return $"{Enum.GetName(typeof(Race), Race)}: {Name}, Уровень: {Level}, Ранг: {Enum.GetName(typeof(Rank), Rank)}, Цена: {Price}"; }
    }
}