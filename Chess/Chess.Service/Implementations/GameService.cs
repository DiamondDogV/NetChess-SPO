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
                return Task.FromResult(new SelectOutcome { Success = false, Error = null });

            var piece = board[req.FromY, req.FromX];
            if (piece.ChessType == CMT.None || !piece.IsMy)
                return Task.FromResult(new SelectOutcome { Success = false, Error = null });

            // Создаем контекст для En Passant
            var context = new MoveContext();
            if (room.EnPassantX.HasValue && room.EnPassantY.HasValue)
                context.EnPassantTarget = new Point(room.EnPassantX.Value, room.EnPassantY.Value);

            piece.Position = new Point(req.FromX, req.FromY);
            piece.ShowMoves(in board, context, out MovesType[,] rawMoves);

            var validMoves = new List<List<int>>();
            var myKing = ChessHelper.FindMyKing(board);

            for (int y = 0; y < 8; y++)
            {
                for (int x = 0; x < 8; x++)
                {
                    if (rawMoves[y, x] != MovesType.None)
                    {
                        if (myKing == null)
                        {
                            validMoves.Add(new List<int> { x, y, (int)rawMoves[y, x] });
                            continue;
                        }

                        IChess[,] simBoard = new IChess[8, 8];
                        ChessHelper.CopyMatrix(board, ref simBoard);

                        for (int sy = 0; sy < 8; sy++)
                            for (int sx = 0; sx < 8; sx++)
                                if (simBoard[sy, sx].ChessType != CMT.None)
                                    simBoard[sy, sx].Position = new Point(sx, sy);

                        // Если это En Passant на симуляции, удаляем пешку
                        if (piece is Pawn && req.FromX != x && board[y, x].ChessType == CMT.None && context.EnPassantTarget.HasValue)
                        {
                            var ep = context.EnPassantTarget.Value;
                            simBoard[ep.Y, ep.X] = new Cell();
                        }

                        var movedPiece = simBoard[req.FromY, req.FromX];
                        simBoard[y, x] = movedPiece;
                        simBoard[y, x].Position = new Point(x, y);
                        simBoard[req.FromY, req.FromX] = new Cell();

                        var simKing = ChessHelper.FindMyKing(simBoard);

                        if (simKing != null && simKing.CheckStillExist(simBoard, new Point(-1, -1)))
                        {
                            validMoves.Add(new List<int> { x, y, (int)rawMoves[y, x] });
                        }
                    }
                }
            }

            return Task.FromResult(new SelectOutcome { Success = true, Moves = validMoves });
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
            if (selected.ChessType == CMT.None || !selected.IsMy)
                return Task.FromResult(new MoveOutcome { Success = false, Error = "Это не ваша фигура!" });

            var target = new Point(req.ToX, req.ToY);
            var targetPiece = board[req.ToY, req.ToX];

            var context = new MoveContext();
            if (room.EnPassantX.HasValue && room.EnPassantY.HasValue)
                context.EnPassantTarget = new Point(room.EnPassantX.Value, room.EnPassantY.Value);

            bool isMove = false;
            bool isBeat = false;
            bool isCastling = false;

            if (selected is King king)
            {
                if ((req.ToX == 0 || req.ToX == 7) && req.ToY == req.FromY)
                {
                    Point rookPoint = new Point(req.ToX, req.ToY);
                    if (board[req.ToY, req.ToX] is Roock && king.CanMakeRokir(board, rookPoint))
                    {
                        isMove = true;
                        isCastling = true;
                        target = new Point(req.ToX > req.FromX ? 6 : 2, req.FromY);
                    }
                }
                else if (Math.Abs(req.ToX - req.FromX) == 2 && req.ToY == req.FromY)
                {
                    if (king.CanMakeRokir(board, new Point(req.ToX > req.FromX ? 7 : 0, req.FromY)))
                    {
                        isMove = true;
                        isCastling = true;
                        target = new Point(req.ToX, req.FromY);
                    }
                }
            }

            if (!isCastling)
            {
                if (targetPiece.ChessType == CMT.None)
                {
                    if (selected is Pawn && req.FromX != req.ToX)
                    {
                        if (context.EnPassantTarget.HasValue && context.EnPassantTarget.Value.X == req.ToX)
                        {
                            isBeat = true;
                        }
                        else
                        {
                            isMove = false;
                        }
                    }
                    else
                    {
                        isMove = selected.CanMove(board, context, target);
                    }
                }
                else if (!targetPiece.IsMy)
                {
                    isBeat = selected.CanBeat(in board, target);
                }
                else
                {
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
                int kingToX = (req.ToX == 7 || target.X == 6) ? 6 : 2;
                int rookFromX = (req.ToX == 7 || target.X == 6) ? 7 : 0;
                int rookToX = (req.ToX == 7 || target.X == 6) ? 5 : 3;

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
                if (isBeat && selected is Pawn && targetPiece.ChessType == CMT.None)
                {
                    if (context.EnPassantTarget.HasValue)
                    {
                        var ep = context.EnPassantTarget.Value;
                        board[ep.Y, ep.X] = new Cell();
                    }
                }

                selected.Position = target;
                board[req.ToY, req.ToX] = selected;
                board[req.FromY, req.FromX] = new Cell();
                selected.IsFirstMove = false;

                if (selected.ChessType == CMT.Pawn && (req.ToY == 0 || req.ToY == 7))
                {
                    IChess promotedPiece = req.PromotionPiece switch
                    {
                        "R" => new Roock(selected.IsBlack, target, selected.IsMy, false),
                        "B" => new Slon(selected.IsBlack, target, selected.IsMy, false),
                        "N" => new Knight(selected.IsBlack, target, selected.IsMy, false),
                        _ => new Ferz(selected.IsBlack, target, selected.IsMy, false)
                    };
                    board[req.ToY, req.ToX] = promotedPiece;
                }
            }
            room.BoardState = ChessHelper.Serialize(board);
            room.IsWhiteTurn = !room.IsWhiteTurn;

            if (selected is Pawn && Math.Abs(req.ToY - req.FromY) == 2)
            {
                room.EnPassantX = req.ToX;
                room.EnPassantY = req.ToY;
            }
            else
            {
                room.EnPassantX = null;
                room.EnPassantY = null;
            }

            ApplyIsMy(board, !playerIsWhite);

            bool isMate = ChessHelper.isMat(board, target);
            room.IsMate = isMate;

            if (!isMate)
            {
                room.IsDraw = ChessHelper.isStalemate(board);

                if (!room.IsDraw)
                {
                    room.IsDraw = ChessHelper.IsInsufficientMaterial(board);
                }
            }
            else
            {
                room.IsDraw = false;
            }

            return Task.FromResult(new MoveOutcome
            {
                Success = true,
                Board = board,
                IsWhiteTurn = room.IsWhiteTurn,
                IsMate = room.IsMate,
                IsDraw = room.IsDraw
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
    }
}