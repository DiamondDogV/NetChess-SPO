using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chess.Domain.Entities
{
    public class Match
    {
        public long Id { get; set; }
        public long WhitePlayerId { get; set; }
        public long BlackPlayerId { get; set; }

        public sbyte Result { get; set; }

        public int WhiteEloChange { get; set; }
        public int BlackEloChange { get; set; }

        public bool IsFriendly { get; set; }

        public string RoomName { get; set; }
        public DateTime PlayedAt { get; set; }
    }
}
