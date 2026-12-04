using Chess.Domain.Entities;

namespace Chess.Models
{
    public class ProfileViewModel
    {
        public string Login { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public short EloRating { get; set; }
        public DateTime CreatedAt { get; set; }

        public List<Match> Matches { get; set; } = new List<Match>();
    }
}
