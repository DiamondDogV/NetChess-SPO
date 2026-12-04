using Chess.Domain.Entities;
using Chess.Domain.Responces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chess.Service.Interfaces
{
    public interface IMatchService
    {
        Task<IBaseResponce<bool>> ProcessGameEndAsync(ActiveRoom room, bool isWhiteWinner, bool isFriendly);
    }
}
