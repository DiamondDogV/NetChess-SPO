using Chess.Domain.DTO;
using Chess.Domain.Entities;
using Chess.Domain.Helpers;
using Chess.Domain.Interfaces;
using Chess.Service.Interfaces;
using System.Drawing;
using static Chess.Domain.Enums.Enums;

namespace Chess.Service.Implementations
{
    public class GameService : IGameService
    {
        public Task<SelectOutcome> SelectPieceAsync(ActiveRoom room, bool playerIsWhite, MoveRequest req)
        {
            var board = ChessHelper.Deserialize(room.BoardState);
            ApplyIsMy(board, playerIsWhite);

            if (!IsInside(req.FromX, req.FromY))
                return Task.FromResult(new SelectOutcome { Success = false, Error = "Клетка вне доски" });

            var piece = board[req.FromY, req.FromX];
            if (piece.ChessType == CMT.None)
                return Task.FromResult(new SelectOutcome { Success = false, Error = "Пустая клетка" });
            if (!piece.IsMy)
                return Task.FromResult(new SelectOutcome { Success = false, Error = "Это не ваша фигура!" });

            piece.ShowMoves(in board, out MovesType[,] movesMatrix);
            return Task.FromResult(new SelectOutcome
            {
                Success = true,
                Moves = ConvertMovesToJson(movesMatrix)
            });
        }

        public Task<MoveOutcome> MakeMoveAsync(ActiveRoom room, bool playerIsWhite, MoveRequest req)
        {
            if (!IsInside(req.FromX, req.FromY) || !IsInside(req.ToX, req.ToY))
                return Task.FromResult(new MoveOutcome { Success = false, Error = "Клетка вне доски" });

            if (req.FromX == req.ToX && req.FromY == req.ToY)
                return Task.FromResult(new MoveOutcome { Success = false, Error = "Фигура должна сдвинуться" });

            var board = ChessHelper.Deserialize(room.BoardState);
            ApplyIsMy(board, playerIsWhite);

            var selected = board[req.FromY, req.FromX];
            if (selected.ChessType == CMT.None)
                return Task.FromResult(new MoveOutcome { Success = false, Error = "Пустая клетка" });
            if (!selected.IsMy)
                return Task.FromResult(new MoveOutcome { Success = false, Error = "Это не ваша фигура!" });

            var target = new Point(req.ToX, req.ToY);
            var targetPiece = board[req.ToY, req.ToX];

            bool isMove = false;
            bool isBeat = false;
            bool isCastling = false;

            // --- Рокировка ---
            if (selected is King king)
            {
                if (Math.Abs(req.ToX - req.FromX) == 2 && req.ToY == req.FromY)
                {
                    if (king.CanMakeRokir(board, target))
                    {
                        isMove = true;
                        isCastling = true;
                    }
                }
                else if (Math.Abs(req.ToX - req.FromX) > 2)
                {
                    Point rookPoint = new Point(req.ToX, req.ToY);
                    if (board[req.ToY, req.ToX] is Roock)
                    {
                        if (king.CanMakeRokir(board, rookPoint))
                        {
                            isMove = true;
                            isCastling = true;
                            target = new Point(req.ToX > req.FromX ? 6 : 2, req.FromY);
                        }
                    }
                }
            }

            if (!isCastling)
            {
                if (targetPiece.ChessType == CMT.None)
                {
                    isMove = selected.CanMove(board, target);
                }
                else if (!targetPiece.IsMy)
                {
                    // Бить можно ТОЛЬКО чужую фигуру
                    isBeat = selected.CanBeat(in board, target);
                }
                else
                {
                    // Цель — своя фигура. Это заведомо недопустимый ход.
                    return Task.FromResult(new MoveOutcome { Success = false, Error = "Нельзя бить свою фигуру" });
                }
            }

            if (!isMove && !isBeat)
                return Task.FromResult(new MoveOutcome { Success = false, Error = "Недопустимый ход" });

            var myKing = ChessHelper.FindMyKing(board);
            if (!ChessHelper.EmulateMoves(board, selected, new Point(req.FromX, req.FromY), target, myKing))
                return Task.FromResult(new MoveOutcome { Success = false, Error = "Король под шахом" });

            if (isCastling)
            {
                int row = req.FromY;
                int kingToX, rookFromX, rookToX;

                if (req.ToX > req.FromX)
                {
                    kingToX = 6;
                    rookFromX = 7;
                    rookToX = 5;
                }
                else
                {
                    kingToX = 2;
                    rookFromX = 0;
                    rookToX = 3;
                }

                var rook = board[row, rookFromX];
                var kingPiece = board[row, req.FromX];

                board[row, req.FromX] = new Cell();
                board[row, rookFromX] = new Cell();

                kingPiece.Position = new Point(kingToX, row);
                board[row, kingToX] = kingPiece;
                kingPiece.IsFirstMove = false;

                rook.Position = new Point(rookToX, row);
                board[row, rookToX] = rook;
                rook.IsFirstMove = false;
            }
            else
            {
                selected.Position = target;
                board[req.ToY, req.ToX] = selected;
                board[req.FromY, req.FromX] = new Cell();
                selected.IsFirstMove = false;

                if (selected.ChessType == CMT.Pawn && (req.ToY == 0 || req.ToY == 7))
                {
                    board[req.ToY, req.ToX] = new Ferz(selected.IsBlack, target, selected.IsMy, false);
                }
            }

            room.BoardState = ChessHelper.Serialize(board);
            room.IsWhiteTurn = !room.IsWhiteTurn;

            ApplyIsMy(board, !playerIsWhite);
            bool isMate = ChessHelper.isMat(board, target);
            room.IsMate = isMate;

            return Task.FromResult(new MoveOutcome
            {
                Success = true,
                Board = board,
                IsWhiteTurn = room.IsWhiteTurn,
                IsMate = isMate
            });
        }

        private static bool IsInside(int x, int y) => x >= 0 && x < 8 && y >= 0 && y < 8;

        private static void ApplyIsMy(IChess[,] board, bool playerIsWhite)
        {
            for (int y = 0; y < 8; y++)
                for (int x = 0; x < 8; x++)
                    if (board[y, x].ChessType != CMT.None)
                        board[y, x].IsMy = board[y, x].IsBlack != playerIsWhite;
        }

        private static List<List<int>> ConvertMovesToJson(MovesType[,] moves)
        {
            var result = new List<List<int>>();
            for (int y = 0; y < 8; y++)
                for (int x = 0; x < 8; x++)
                    if (moves[y, x] != MovesType.None)
                        result.Add(new List<int> { x, y, (int)moves[y, x] });
            return result;
        }
    }
}