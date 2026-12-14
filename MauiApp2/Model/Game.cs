
using SQLite;

namespace IsraeliBasketballApp.Models
{
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Unique, NotNull]
        public string Username { get; set; }

        [NotNull]
        public string Password { get; set; }

        public string Email { get; set; }

        public int? FavoriteTeamId { get; set; }

      
    }
}


