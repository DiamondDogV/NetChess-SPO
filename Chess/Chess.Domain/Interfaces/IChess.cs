using Chess.Domain.Entities;
using System.Drawing;
using static Chess.Domain.Enums.Enums;

namespace Chess.Domain.Interfaces
{
    public interface IChess
    {
        CMT ChessType { get; set; }
        bool IsBlack { get; set; }

        byte Price { get; set; }
        bool IsMy { get; set; }
        Point Position { get; set; }

        bool IsFirstMove { get; set; }

        void ShowMoves(in IChess[,] matrix, MoveContext context, out MovesType[,] movesMatrix);
        bool CanBeat(in IChess[,] matrix, Point to);
        bool CanMove(in IChess[,] matrix, MoveContext context, Point to);
    }
}