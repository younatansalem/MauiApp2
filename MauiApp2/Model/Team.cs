
using SQLite;

namespace IsraeliBasketballApp.Models
{
    public class Team
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Unique]
        public string ExternalId { get; set; }

        [NotNull]
        public string Name { get; set; }

        public string City { get; set; }

        public string LogoUrl { get; set; }
    }
}

