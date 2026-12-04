using System.Drawing;

namespace Chess.Domain.Entities
{
    public class MoveContext
    {
        public Point? EnPassantTarget { get; set; }
    }
}