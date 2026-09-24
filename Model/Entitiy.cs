using System;
using System.Collections.Generic;
using System.Security.Policy;

namespace Model
{
    internal class NameListAttribute : Attribute 
    {
        public string[] Names { get; }
        public NameListAttribute(params string[] names) => Names = names;
    }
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
    public enum Rank 
    {
        Обычный,
        Опытный,
        Ветеран
    }

    public class Entity
    {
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

            id = Guid.NewGuid();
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
            id = Guid.NewGuid();
            Name = entity.Name;
            Race = entity.Race;
            Rank = entity.Rank;
            Yield = entity.GetBaseYield();
            Price = entity.Price;
            Level = entity.Level;
        }
        public Guid id;
        public Race Race;
        public Rank Rank;
        public string Name { get; set; }
        public int Price { get; set; }
        public int Level { get; set; }

        private int _baseYield;
        public int Yield
        {
            get
            {
                if (Level <= 0)
                    return 0;

                int impact = (int)Math.Round(_baseYield * (((Level * 2) / 100.0) + 1));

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
        public int GetBaseYield() => _baseYield;

        /// <summary>
        /// Возвращает независимую копию юнита с новым id.
        /// Изменения копии не влияют на оригинал.
        /// </summary>
        public Entity Clone()
        {
            return new Entity(this);
        }
        /// <summary>
        /// Возвращает строку с краткой информацией о юните для отображения в консоли.
        /// </summary>
        /// <returns>Строка с информацией</returns>
        public string Info() { return $"{Enum.GetName(typeof(Race), Race)}: {Name}, Уровень: {Level}, Ранг: {Enum.GetName(typeof(Rank), Rank)}, Цена: {Price}"; }
    }
}