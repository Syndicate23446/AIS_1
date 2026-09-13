using System;
using System.Collections.Generic;
using System.Diagnostics;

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
        public Guid id;
        public Race Race;
        public Rank Rank;
        public string Name { get; set; }
        public int Health {  get; set; }
        public int Damage {  get; set; }
        public int Defense { get; set; }
        public int Level { get; set; }
        public string Info() { return $"{Enum.GetName(typeof(Race), Race)}: {Name}, Здоровье: {Health}, Урон: {Damage}, Защита {Defense}, Уровень: {Level}, Ранг: {Enum.GetName(typeof(Rank), Rank)}"; }
    }
}