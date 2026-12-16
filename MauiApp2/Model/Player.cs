

using SQLite;

namespace IsraeliBasketballApp.Models
{
    public class Player
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull]
        public string Name { get; set; }

        public int TeamId { get; set; }

        public string Position { get; set; }

        public int? JerseyNumber { get; set; }

        public int? HeightCm { get; set; }

        public int GamesPlayed { get; set; }

        public double? PointsPerGame { get; set; }

        public double? MinutesPerGame { get; set; }

        public double? ReboundsPerGame { get; set; }

        public double? AssistsPerGame { get; set; }

        public string ImageUrl { get; set; }
    }
}


