using Chess.Domain.Interfaces;
using System;
using System.Drawing;
using static Chess.Domain.Enums.Enums;

namespace Chess.Domain.Entities
{
    public class King : IChess
    {
        public CMT ChessType { get; set; } = CMT.King;
        public bool IsBlack { get; set; }
        public byte Price { get; set; } = 0;
        public bool IsCanJump { get; set; } = false;
        public Point Position { get; set; }
        public bool IsFirstMove { get; set; }
        public bool IsMy { get; set; }

        public King(bool isBlask, Point position, bool isMy, bool isFirstMove)
        {
            IsFirstMove = isFirstMove;
            IsBlack = isBlask;
            Position = position;
            IsMy = isMy;
        }

        public bool CheckStillExist(in IChess[,] matrix, Point emulation)
        {
            int targetX = (emulation.X != -1) ? emulation.X : Position.X;
            int targetY = (emulation.Y != -1) ? emulation.Y : Position.Y;
            Point targetPoint = new Point(targetX, targetY);

            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (matrix[i, j].ChessType != CMT.None && !matrix[i, j].IsMy)
                    {
                        matrix[i, j].Position = new Point(j, i);
                        if (matrix[i, j].CanBeat(matrix, targetPoint))
                        {
                            return false;
                        }
                    }
                }
            }
            return true;
        }

        void CheckMove(int Y, int X, ref MovesType[,] movesMatrix, in IChess[,] matrix, King king)
        {
            if (Y >= 0 && Y <= 7 && X >= 0 && X <= 7)
            {
                movesMatrix[Y, X] = matrix[Y, X].ChessType == CMT.None ? MovesType.Move :
                     (matrix[Y, X].ChessType != CMT.None && !matrix[Y, X].IsMy) ?
                     MovesType.Beat : MovesType.None;
            }
        }

        public bool CanMakeRokir(in IChess[,] matrix, Point to)
        {
            if (to.X == 7 && Position.Y == to.Y)
            {
                if (IsFirstMove && matrix[Position.Y, 7] is Roock rook && rook.IsFirstMove)
                {
                    if (matrix[Position.Y, 5].ChessType == CMT.None && matrix[Position.Y, 6].ChessType == CMT.None)
                    {
                        if (CheckStillExist(matrix, new Point(-1, -1)) &&
                            CheckStillExist(matrix, new Point(5, Position.Y)) &&
                            CheckStillExist(matrix, new Point(6, Position.Y)))
                        {
                            return true;
                        }
                    }
                }
            }
            else if (to.X == 0 && Position.Y == to.Y)
            {
                if (IsFirstMove && matrix[Position.Y, 0] is Roock rook && rook.IsFirstMove)
                {
                    if (matrix[Position.Y, 1].ChessType == CMT.None &&
                        matrix[Position.Y, 2].ChessType == CMT.None &&
                        matrix[Position.Y, 3].ChessType == CMT.None)
                    {
                        if (CheckStillExist(matrix, new Point(-1, -1)) &&
                            CheckStillExist(matrix, new Point(3, Position.Y)) &&
                            CheckStillExist(matrix, new Point(2, Position.Y)))
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        public void ShowMoves(in IChess[,] matrix, MoveContext context, out MovesType[,] movesMatrix)
        {
            movesMatrix = new MovesType[8, 8];
            CheckMove(Position.Y - 1, Position.X + 1, ref movesMatrix, matrix, this);
            CheckMove(Position.Y - 1, Position.X - 1, ref movesMatrix, matrix, this);
            CheckMove(Position.Y - 1, Position.X, ref movesMatrix, matrix, this);
            CheckMove(Position.Y + 1, Position.X - 1, ref movesMatrix, matrix, this);
            CheckMove(Position.Y + 1, Position.X + 1, ref movesMatrix, matrix, this);
            CheckMove(Position.Y + 1, Position.X, ref movesMatrix, matrix, this);
            CheckMove(Position.Y, Position.X - 1, ref movesMatrix, matrix, this);
            CheckMove(Position.Y, Position.X + 1, ref movesMatrix, matrix, this);

            if (CanMakeRokir(matrix, new Point(7, Position.Y)))
            {
                movesMatrix[Position.Y, 7] = MovesType.Move;
            }

            if (CanMakeRokir(matrix, new Point(0, Position.Y)))
            {
                movesMatrix[Position.Y, 0] = MovesType.Move;
            }
        }

        public bool CanBeat(in IChess[,] matrix, Point to)
        {
            if ((Position.Y - 1 == to.Y) && (Position.X - 1 == to.X) ||
              (Position.Y - 1 == to.Y) && (Position.X == to.X) ||
              (Position.Y - 1 == to.Y) && (Position.X + 1 == to.X) ||
              (Position.Y + 1 == to.Y) && (Position.X - 1 == to.X) ||
              (Position.Y + 1 == to.Y) && (Position.X == to.X) ||
              (Position.Y + 1 == to.Y) && (Position.X + 1 == to.X) ||
              (Position.Y == to.Y) && (Position.X - 1 == to.X) ||
              (Position.Y == to.Y) && (Position.X + 1 == to.X))
            {
                IsFirstMove = false;
                return (true);
            }
            return (false);
        }

        public bool CanMove(in IChess[,] matrix, MoveContext context, Point to)
        {
            if ((Position.Y - 1 == to.Y) && (Position.X - 1 == to.X) ||
               (Position.Y - 1 == to.Y) && (Position.X == to.X) ||
               (Position.Y - 1 == to.Y) && (Position.X + 1 == to.X) ||
               (Position.Y + 1 == to.Y) && (Position.X - 1 == to.X) ||
               (Position.Y + 1 == to.Y) && (Position.X == to.X) ||
               (Position.Y + 1 == to.Y) && (Position.X + 1 == to.X) ||
               (Position.Y == to.Y) && (Position.X - 1 == to.X) ||
               (Position.Y == to.Y) && (Position.X + 1 == to.X))
            {
                IsFirstMove = false;
                return (true);
            }
            return (false);
        }
    }
}