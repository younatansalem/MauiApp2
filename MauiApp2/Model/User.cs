
using SQLite;

namespace IsraeliBasketballApp.Models
{
    public class Game
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Unique]
        public string ExternalId { get; set; }

        public int HomeTeamId { get; set; }

        public int AwayTeamId { get; set; }

        public int? HomeScore { get; set; }

        public int? AwayScore { get; set; }

        public DateTime GameDate { get; set; }

        public bool IsFinished { get; set; }
    }
}

