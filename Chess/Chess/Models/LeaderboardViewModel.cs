using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chess.Models
{
    public class LeaderboardViewModel
    {
        public int Rank { get; set; }
        public string DisplayName { get; set; }
        public short EloRating { get; set; }
        public bool IsCurrentUser { get; set; }
    }
}
