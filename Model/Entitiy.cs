using System;

namespace Model
{
    public enum Race 
    {
        Человек,
        Эльф,
        Нежить,
        Небожитель,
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
        /// <param name="health">Здоровье. Должно быть не меньше 1.</param>
        /// <param name="damage">Урон. Не может быть отрицательным.</param>
        /// <param name="defense">Защита. Не может быть отрицательной.</param>
        /// <param name="price">Цена. Должна быть не меньше 1.</param>
        public Entity(string name, Race race, Rank rank, int health, int damage, int defense, int price)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя не может быть пустым");
            if (health < 1)
                throw new ArgumentException("Здоровье должно быть >= 1");
            if (damage < 0)
                throw new ArgumentException("Урон не может быть отрицательным");
            if (defense < 0)
                throw new ArgumentException("Защита не может быть отрицательной");
            if (price < 1)
                throw new ArgumentException("Цена должна быть >= 1");

            id = Guid.NewGuid();
            Name = name;
            Race = race;
            Rank = rank;
            Health = health;
            Damage = damage;
            Defense = defense;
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
            Health = entity.Health;
            Damage = entity.Damage;
            Defense = entity.Defense;
            Price = entity.Price;
            Level = entity.Level;
        }
        public Guid id;
        public Race Race;
        public Rank Rank;
        public string Name { get; set; }
        public int Health {  get; set; }
        public int Damage {  get; set; }
        public int Defense { get; set; }
        public int Price { get; set; }
        public int Level { get; set; }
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
        public string Info() { return $"{Enum.GetName(typeof(Race), Race)}: {Name}, Здоровье: {Health}, " +
                $"Урон: {Damage}, Защита {Defense}, Уровень: {Level}, Ранг: {Enum.GetName(typeof(Rank), Rank)}, Цена: {Price}"; }
    }
}