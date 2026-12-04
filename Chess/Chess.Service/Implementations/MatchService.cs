using Chess.Dal.Interfaces;
using Chess.Domain.Entities;
using Chess.Domain.Responces;
using Chess.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chess.Service.Implementations
{
    public class MatchService : IMatchService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMatchRepository _matchRepository;

        public MatchService(IUserRepository userRepository, IMatchRepository matchRepository)
        {
            _userRepository = userRepository;
            _matchRepository = matchRepository;
        }

        public async Task<IBaseResponce<bool>> ProcessGameEndAsync(ActiveRoom room, bool isWhiteWinner, bool isFriendly)
        {
            if (room.OwnerUserId == null || room.GuestUserId == null)
                return new BaseResponce<bool> { Data = false, Code = Domain.Enums.Enums.ResponceCodes.InvalidParameter };

            var owner = await _userRepository.SelectById(room.OwnerUserId.Value);
            var guest = await _userRepository.SelectById(room.GuestUserId.Value);

            if (owner == null || guest == null)
                return new BaseResponce<bool> { Data = false, Code = Domain.Enums.Enums.ResponceCodes.UserDoesntExist };

            var whiteUser = room.IsWhite ? owner : guest;
            var blackUser = room.IsWhite ? guest : owner;

            int whiteEloChange = 0;
            int blackEloChange = 0;

            if (!isFriendly)
            {
                double rWhite = whiteUser.EloRating;
                double rBlack = blackUser.EloRating;
                const double k = 20; 

                double eWhite = 1 / (1 + Math.Pow(10, (rBlack - rWhite) / 400.0));
                double eBlack = 1 / (1 + Math.Pow(10, (rWhite - rBlack) / 400.0));

                double sWhite = isWhiteWinner ? 1.0 : 0.0;
                double sBlack = isWhiteWinner ? 0.0 : 1.0;

                double newWhiteElo = Math.Round(rWhite + k * (sWhite - eWhite));
                double newBlackElo = Math.Round(rBlack + k * (sBlack - eBlack));

                whiteEloChange = (int)(newWhiteElo - rWhite);
                blackEloChange = (int)(newBlackElo - rBlack);

                whiteUser.EloRating += (short)whiteEloChange;
                blackUser.EloRating += (short)blackEloChange;

                await _userRepository.UpdateRange(new[] { whiteUser, blackUser });
            }

            var match = new Match
            {
                WhitePlayerId = whiteUser.Id,
                BlackPlayerId = blackUser.Id,
                Result = (sbyte)(isWhiteWinner ? 1 : -1),
                WhiteEloChange = whiteEloChange,
                BlackEloChange = blackEloChange,
                IsFriendly = isFriendly,
                RoomName = room.Name,
                PlayedAt = DateTime.UtcNow
            };

            await _matchRepository.Create(match);

            return new BaseResponce<bool> { Data = true, Code = Domain.Enums.Enums.ResponceCodes.Ok };
        }
    }
}
