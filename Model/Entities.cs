using System;

namespace Model
{
    [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.Property)]
    public class DisplayNameAttribute : Attribute
    {
        public string Name { get; }
        public DisplayNameAttribute(string name) => Name = name;
    }
    public enum Rank 
    {
        Normal,
        Inferior,
        Superior
    }
    public abstract class Entity
    {
        public string Name { get; set; }
        public abstract string Info();
    }
    public class Monster : Entity
    {
        [DisplayName("Тип монстра")]
        public string Type { get; set; }
        [DisplayName("Ранг монстра от 0 до 2")]
        public Rank Rank { get; set; }
        private int _level;

        [DisplayName("Уровень от 1 до 99")]
        public int Level 
        {   
            get => _level;
            set 
            {
                if (value < 1) { _level = 1; }
                if (value > 99) { _level = 99; }
                else { _level = value; }
            }
        }
        public Monster([DisplayName("Имя")] string name,
            [DisplayName("Тип монстра")] string type, 
            [DisplayName("Ранг монстра от 0 до 2")] Rank rank,
            [DisplayName("Уровень от 1 до 99")] int level)
        {
            Name = name;
            Type = type;
            Rank = rank;
            Level = level;
        }

        public string Attack() 
        {
            return $"{Name} наносит урон";
        }

        public string Defend() 
        {
            return $"{Name} защищается";
        }

        public override string Info() => $"[Монстр] {Name} ({Type}), Уровень: {Level}, Ранг: {Rank}";
    }
}
