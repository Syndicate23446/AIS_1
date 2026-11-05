using System;
using System.ComponentModel.DataAnnotations.Schema;
using Shared;

namespace Model
{
    [Table("GameStates")]
    public class GameState : IDomainObject
    {
        public GameState() 
        {
            Id = Guid.NewGuid();
            Gold = 500;
            PrestigeLevel = 0;
            RandomUnitCost = 200;
        }
        public Guid Id { get; private set; }

        public long Gold { get; set; }

        public int PrestigeLevel { get; set; }

        public int RandomUnitCost { get; set; }
    }
}
