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
        
        private Rank _rank;
        [DisplayName("Ранг монстра от 0 до 2")]
        public Rank Rank 
        { 
            get => _rank;
            set
            {
                if (!Enum.IsDefined(typeof(Rank), value))
                {
                    _rank = Rank.Normal;
                }
                else
                {
                    _rank = value;
                }
            }
        }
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

    public enum BirdSkill
    {
        None,
        Predator,   
        KeenEye,
        Claws,
        Camouflage
    }

    public class Bird : Entity
    {
        [DisplayName("Вид")]
        public string Specie { get; set; }
        
        private BirdSkill _skill;
        public BirdSkill Skill
        {
            get => _skill;
            set
            {
                if (!Enum.IsDefined(typeof(BirdSkill), value))
                {
                    _skill = BirdSkill.None;
                }
                else
                {
                    _skill = value;
                }
            }
        }

        private int _flightSpeed;
        [DisplayName("Скорость полета")]
        public int FlightSpeed
        {
            get => _flightSpeed;
            set 
            { 
                if (value < 0) { _flightSpeed = 0; }
                else if (value > 200) { _flightSpeed = 200; }
                else { _flightSpeed = value; }
            }
        }
        
        public Bird([DisplayName("Имя")] string name, [DisplayName("Вид птицы")] string specie, [DisplayName("Навык (0 - None, 1 - Predator, 2 - KeenEye, 3 - Claws, 4 - Camouflage)")] BirdSkill skill, [DisplayName("Скорость полета")] int flightSpeed)
        {
            Name = name;
            Specie = specie;
            Skill = skill;
            FlightSpeed = flightSpeed;
        }

        public string Fly()
        {
            return $"{Name} летит со скоростью {FlightSpeed} км/ч";
        }

        public override string Info() => $"[Птица] {Name} ({Specie}), Навык: {Skill}, Скорость полета: {FlightSpeed}";
    }
}
