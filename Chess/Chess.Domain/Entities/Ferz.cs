using Chess.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Chess.Domain.Enums.Enums;
using static Chess.Domain.Helpers.ChessHelper;

namespace Chess.Domain.Entities
{
    public class Ferz : IChess
    {
        public CMT ChessType { get; set; } = CMT.Ferz;
        public bool IsBlack { get; set; }

        public byte Price { get; set; } = 8;
        public bool IsCanJump { get; set; } = false;
        public Point Position { get; set; }
        public bool IsMy { get; set; }

        public bool IsFirstMove { get; set; }

        public Ferz(bool isBlask, Point position, bool isMy,bool isFirstMove)
        {
            IsFirstMove = isFirstMove;
            IsBlack = isBlask;
            Position = position;
            IsMy = isMy;
        }

        public void ShowMoves(in IChess[,] matrix, MoveContext context, out MovesType[,] movesMatrix)
        {
            movesMatrix = new MovesType[8, 8];

            int[] dx = { 1, 1, -1, -1, 1, -1, 0, 0 };
            int[] dy = { 1, -1, 1, -1, 0, 0, 1, -1 };

            for (int dir = 0; dir < 8; dir++)
            {
                int x = Position.X + dx[dir];
                int y = Position.Y + dy[dir];

                while (x >= 0 && x < 8 && y >= 0 && y < 8)
                {
                    if (matrix[y, x].ChessType == CMT.None)
                    {
                        movesMatrix[y, x] = MovesType.Move;
                    }
                    else
                    {
                        if (!matrix[y, x].IsMy)
                        {
                            movesMatrix[y, x] = MovesType.Beat; 
                        }
                        break;
                    }
                    x += dx[dir];
                    y += dy[dir];
                }
            }
        }

        public bool CanBeat(in IChess[,] matrix, Point to)
        {
            King king = FindMyKing(matrix);
            for (int i = Position.Y + 1, j = Position.X + 1; i < 8 && j < 8; i++, j++)
            {
                if (matrix[i, j].ChessType != CMT.None && (i == to.Y && j == to.X))
                {
                    return (true);
                }
                if (matrix[i, j].ChessType != CMT.None && !(i == to.Y && j == to.X))
                    break;
            }
            for (int i = Position.Y - 1, j = Position.X + 1; i >= 0 && j < 8; i--, j++)
            {
                if (matrix[i, j].ChessType != CMT.None && (i == to.Y && j == to.X))
                {
                    return (true);
                }
                if (matrix[i, j].ChessType != CMT.None && !(i == to.Y && j == to.X))
                    break;
            }

            for (int i = Position.Y + 1, j = Position.X - 1; i < 8 && j >= 0; i++, j--)
            {
                if (matrix[i, j].ChessType != CMT.None && (i == to.Y && j == to.X))
                {
                    return (true);
                }

                if (matrix[i, j].ChessType != CMT.None && !(i == to.Y && j == to.X))
                    break;
            }
            for (int i = Position.Y - 1, j = Position.X - 1; i >= 0 && j >= 0; i--, j--)
            {
                if (matrix[i, j].ChessType != CMT.None && (i == to.Y && j == to.X))
                {
                    return (true);
                }

                if (matrix[i, j].ChessType != CMT.None && !(i == to.Y && j == to.X))
                    break;
            }
            for (int i = Position.Y + 1; i < 8; i++)
            {
                if (matrix[i, Position.X].ChessType != CMT.None && (i == to.Y && Position.X == to.X))
                {
                    return (true);
                }

                if (matrix[i, Position.X].ChessType != CMT.None && !(i == to.Y && Position.X == to.X))
                    break;
            }
            for (int i = Position.Y - 1; i >= 0; i--)
            {
                if (matrix[i, Position.X].ChessType != CMT.None && (i == to.Y && Position.X == to.X))
                {
                    return (true);
                }
                if (matrix[i, Position.X].ChessType != CMT.None && !(i == to.Y && Position.X == to.X))
                    break;
            }

            for (int i = Position.X + 1; i < 8; i++)
            {
                if (matrix[Position.Y, i].ChessType != CMT.None && (Position.Y == to.Y && i == to.X))
                {
                    return (true);
                }
                if (matrix[Position.Y, i].ChessType != CMT.None && !(Position.Y == to.Y && i == to.X))
                    break;
            }
            for (int i = Position.X - 1; i >= 0; i--)
            {
                if (matrix[Position.Y, i].ChessType != CMT.None && (Position.Y == to.Y && i == to.X))
                {
                    return (true);
                }
                if (matrix[Position.Y, i].ChessType != CMT.None && !(Position.Y == to.Y && i == to.X))
                    break;
            }
            return (false);
        }

        public bool CanMove(in IChess[,] matrix, MoveContext context, Point to)
        {
            King king = FindMyKing(matrix);
            bool isBeatMyKing = false, isBeatKing = false;
            for (int i = Position.Y + 1; i < 8; i++)
            {
                if (matrix[i, Position.X].ChessType == CMT.None && (i == to.Y && Position.X == to.X))
                {
                    return (true);
                }
                if (matrix[i, Position.X].ChessType != CMT.None && !(i == to.Y && Position.X == to.X))
                    break;
            }
            for (int i = Position.Y - 1; i >= 0; i--)
            {
                if (matrix[i, Position.X].ChessType == CMT.None && (i == to.Y && Position.X == to.X))
                {
                    return (true);
                }
                if (matrix[i, Position.X].ChessType != CMT.None && !(i == to.Y && Position.X == to.X))
                    break;
            }

            for (int i = Position.X + 1; i < 8; i++)
            {
                if (matrix[Position.Y, i].ChessType == CMT.None && (Position.Y == to.Y && i == to.X))
                {
                    return (true);
                }
                if (matrix[Position.Y, i].ChessType != CMT.None && !(Position.Y == to.Y && i == to.X))
                    break;
            }
            for (int i = Position.X - 1; i >= 0; i--)
            {
                if (matrix[Position.Y, i].ChessType == CMT.None && (Position.Y == to.Y && i == to.X))
                {
                    return (true);
                }
                if (matrix[Position.Y, i].ChessType != CMT.None && !(Position.Y == to.Y && i == to.X))
                    break;
            }
            for (int i = Position.Y + 1, j = Position.X + 1; i < 8 && j < 8; i++, j++)
            {
                if (matrix[i, j].ChessType == CMT.None && (i == to.Y && j == to.X))
                {
                    return (true);
                }
                if (matrix[i, j].ChessType != CMT.None && !(i == to.Y && j == to.X))
                    break;
            }
            for (int i = Position.Y - 1, j = Position.X + 1; i >= 0 && j < 8; i--, j++)
            {
                if (matrix[i, j].ChessType == CMT.None && (i == to.Y && j == to.X))
                {
                    return (true);
                }
                if (matrix[i, j].ChessType != CMT.None && !(i == to.Y && j == to.X))
                    break;
            }
            for (int i = Position.Y + 1, j = Position.X - 1; i < 8 && j >= 0; i++, j--)
            {
                if (matrix[i, j].ChessType == CMT.None && (i == to.Y && j == to.X))
                {
                    return (true);
                }
                if (matrix[i, j].ChessType != CMT.None && !(i == to.Y && j == to.X))
                    break;
            }
            for (int i = Position.Y - 1, j = Position.X - 1; i >= 0 && j >= 0; i--, j--)
            {
                if (matrix[i, j].ChessType == CMT.None && (i == to.Y && j == to.X))
                {
                    return (true);
                }
                if (matrix[i, j].ChessType != CMT.None && !(i == to.Y && j == to.X))
                    break;
            }
            return (false);
        }
    }
}
